#include <Wire.h>
#include <LiquidCrystal_I2C.h>
#include <Adafruit_Fingerprint.h>
#include <SoftwareSerial.h>

// --- LCD Setup ---
LiquidCrystal_I2C lcd(0x27, 16, 2);

SoftwareSerial mySerial(4,5); // RX, TX (AS608 TX → D4, RX → D5)
Adafruit_Fingerprint finger(&mySerial);

#define BUZZER_PIN 8

bool isEnrolling = false; // only true during registration mode

void setup() {
  Serial.begin(9600);       // Communication with C#
  mySerial.begin(57600);    // Fingerprint module
  pinMode(BUZZER_PIN, OUTPUT);
  digitalWrite(BUZZER_PIN, LOW);

  // Initialize LCD
  lcd.init();
  lcd.backlight();
  lcd.clear();
  lcd.setCursor(0,0);
  lcd.print("Fingerprint Init...");
  delay(2000);

  // Initialize sensor
  finger.begin(57600);
  if (!finger.verifyPassword()) {
    lcd.clear();
    lcd.print("Sensor Error!");
    while (1) { delay(1); } // halt
  }

  lcd.clear();
  lcd.print("Ready...");
}

void loop() {
  checkSerialCommands();

  if (!isEnrolling) {
    getFingerprintID(); // normal attendance
  }

  delay(100);
}

// -------------------------
// Listen for commands from C#
// -------------------------
void checkSerialCommands() {
  if (Serial.available()) {
    String command = Serial.readStringUntil('\n');
    command.trim();

    if (command == "ENROLL_AUTO") {
      int newID = findNextAvailableID();
      isEnrolling = true;

      lcd.clear();
      lcd.setCursor(0,0);
      lcd.print("Enroll ID:");
      lcd.setCursor(0,1);
      lcd.print(newID);

      Serial.print("ENROLL_ID:");
      Serial.println(newID);

      enrollFingerprint(newID); // blocks until enrollment done
      isEnrolling = false;      // return to attendance mode
      lcd.clear();
      lcd.print("Ready...");
    }
    else if (command.startsWith("DELETE_ID:")) {
      int id = command.substring(10).toInt();
      deleteFingerprintById(id);
    }
    else if (command.equalsIgnoreCase("delete fingerprint")) {
      deleteAllFingerprints();
    }
  }
}

// -------------------------
// Find next available fingerprint ID
// -------------------------
int findNextAvailableID() {
  finger.getTemplateCount();
  for (int i = 1; i <= 200; i++) {
    if (finger.loadModel(i) != FINGERPRINT_OK) return i;
  }
  return finger.templateCount + 1; // fallback
}

// -------------------------
// Enrollment function
// -------------------------
void enrollFingerprint(int id) {
  int p = -1;
  lcd.clear();
  lcd.print("Place Finger...");

  while ((p = finger.getImage()) != FINGERPRINT_OK) {}

  if (finger.image2Tz(1) != FINGERPRINT_OK) { failEnroll(); return; }

  lcd.clear();
  lcd.print("Remove Finger...");
  delay(2000);
  while (finger.getImage() != FINGERPRINT_NOFINGER) {}

  lcd.clear();
  lcd.print("Place Again...");
  while (finger.getImage() != FINGERPRINT_OK) {}

  if (finger.image2Tz(2) != FINGERPRINT_OK) { failEnroll(); return; }

  if (finger.createModel() != FINGERPRINT_OK) { failEnroll(); return; }

  if (finger.storeModel(id) == FINGERPRINT_OK) {
    Serial.print("ENROLL_SUCCESS ID:");
    Serial.println(id);
    lcd.clear();
    lcd.print("Enroll Success!");
    beepSuccess();
  } else {
    failEnroll();
  }
}

// -------------------------
// Failed enrollment
// -------------------------
void failEnroll() {
  Serial.println("ENROLL_FAIL");
  lcd.clear();
  lcd.print("Enroll Failed");
  beepFail();
}

// -------------------------
// Attendance detection
// -------------------------
int getFingerprintID() {
  uint8_t p = finger.getImage();
  if (p != FINGERPRINT_OK) return -1;

  p = finger.image2Tz();
  if (p != FINGERPRINT_OK) return -1;

  p = finger.fingerFastSearch();
  if (p == FINGERPRINT_OK) {
    Serial.print("ID:");
    Serial.println(finger.fingerID);
    lcd.clear();
    lcd.setCursor(0,0);
    lcd.print("Detected ID:");
    lcd.setCursor(0,1);
    lcd.print(finger.fingerID);
    beepSuccess();
    delay(2000);
    lcd.clear();
    lcd.print("Ready...");
    return finger.fingerID;
  }

  return -1;
}

// -------------------------
// Delete functions
// -------------------------
void deleteAllFingerprints() {
  if (finger.emptyDatabase() == FINGERPRINT_OK) {
    Serial.println("DELETE_ALL_SUCCESS");
    lcd.clear(); lcd.print("All Deleted!");
    beepSuccess();
  } else {
    Serial.println("DELETE_ALL_FAIL");
    lcd.clear(); lcd.print("Delete Failed");
  }
  delay(2000);
  lcd.clear();
  lcd.print("Ready...");
}

void deleteFingerprintById(int id) {
  if (finger.deleteModel(id) == FINGERPRINT_OK) {
    Serial.print("DELETE_ID_SUCCESS:");
    Serial.println(id);
    lcd.clear(); lcd.print("Deleted ID:");
    lcd.setCursor(0,1); lcd.print(id);
    beepSuccess();
  } else {
    Serial.print("DELETE_ID_FAIL:");
    Serial.println(id);
    lcd.clear(); lcd.print("Delete Failed");
  }
  delay(2000);
  lcd.clear();
  lcd.print("Ready...");
}

// -------------------------
// Beeps
// -------------------------
void beepSuccess() {
  digitalWrite(BUZZER_PIN, HIGH); delay(150);
  digitalWrite(BUZZER_PIN, LOW); delay(100);
  digitalWrite(BUZZER_PIN, HIGH); delay(150);
  digitalWrite(BUZZER_PIN, LOW);
}

void beepFail() {
  digitalWrite(BUZZER_PIN, HIGH); delay(100);
  digitalWrite(BUZZER_PIN, LOW); delay(100);
}
