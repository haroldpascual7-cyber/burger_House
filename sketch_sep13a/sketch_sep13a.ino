#include <Adafruit_Fingerprint.h>
#include <SoftwareSerial.h>

SoftwareSerial mySerial(4, 5); // RX, TX
Adafruit_Fingerprint finger = Adafruit_Fingerprint(&mySerial);

#define BUZZER_PIN 8
#define BUTTON_PIN 7  // optional register button

void setup() {
  Serial.begin(115200);
  Serial.println("AS608 Fingerprint System (Register + Verify + Buzzer)");

  pinMode(BUZZER_PIN, OUTPUT);
  pinMode(BUTTON_PIN, INPUT_PULLUP); // HIGH by default, LOW when pressed

  mySerial.begin(57600);
  finger.begin(57600);

  if (finger.verifyPassword()) {
    Serial.println("✅ Fingerprint sensor detected!");
  } else {
    Serial.println("❌ Sensor not found or wrong password. Check wiring!");
    while (1) { delay(1); }
  }

  finger.getTemplateCount();
  Serial.print("Sensor has ");
  Serial.print(finger.templateCount);
  Serial.println(" fingerprints stored.");

  Serial.println("Type 'r' to register a new fingerprint or place a finger to verify.");
}

void loop() {
  if (digitalRead(BUTTON_PIN) == LOW) {
    registerFingerprint();
  }

  if (Serial.available()) {
    char c = Serial.read();
    if (c == 'r' || c == 'R') {
      registerFingerprint();
    }
  }

  getFingerprintID();
  delay(50);
}

// ===================== REGISTER FUNCTION =====================
void registerFingerprint() {
  int id = finger.templateCount + 1; // next available ID
  Serial.print("\nStarting enrollment for ID #");
  Serial.println(id);

  int p = -1;
  Serial.println("Place your finger on the sensor...");

  while (p != FINGERPRINT_OK) {
    p = finger.getImage();
  }

  p = finger.image2Tz(1);
  if (p != FINGERPRINT_OK) {
    Serial.println("Error converting image (1)");
    return;
  }

  Serial.println("Remove your finger.");
  delay(2000);
  p = 0;
  while (p != FINGERPRINT_NOFINGER) {
    p = finger.getImage();
  }

  Serial.println("Place the same finger again...");
  p = -1;
  while (p != FINGERPRINT_OK) {
    p = finger.getImage();
  }

  p = finger.image2Tz(2);
  if (p != FINGERPRINT_OK) {
    Serial.println("Error converting image (2)");
    return;
  }

  p = finger.createModel();
  if (p != FINGERPRINT_OK) {
    Serial.println("Failed to create model.");
    return;
  }

  p = finger.storeModel(id);
  if (p == FINGERPRINT_OK) {
    Serial.print("✅ Fingerprint enrolled successfully as ID #");
    Serial.println(id);
    beepSuccess();
  } else {
    Serial.println("❌ Failed to store fingerprint.");
  }
}

// ===================== VERIFY FUNCTION =====================
int getFingerprintID() {
  uint8_t p = finger.getImage();
  if (p != FINGERPRINT_OK) return -1;

  p = finger.image2Tz();
  if (p != FINGERPRINT_OK) return -1;

  p = finger.fingerFastSearch();
  if (p == FINGERPRINT_OK) {
    Serial.print("✅ Found ID #");
    Serial.print(finger.fingerID);
    Serial.print(" (Confidence: ");
    Serial.print(finger.confidence);
    Serial.println(")");
    beepSuccess();
  }
  return finger.fingerID;
}

// ===================== BUZZER FUNCTION =====================
void beepSuccess() {
  digitalWrite(BUZZER_PIN, HIGH);
  delay(150);
  digitalWrite(BUZZER_PIN, LOW);
  delay(100);
  digitalWrite(BUZZER_PIN, HIGH);
  delay(150);
  digitalWrite(BUZZER_PIN, LOW);
}
