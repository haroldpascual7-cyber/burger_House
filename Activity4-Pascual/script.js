// const name = "Harold";
// const age = 27;
// console.log('Name: ${name},Age: ${age}, Status}');

// // arimetic operators
// let x = 10;
// let y =5;
// consule.log('This is Addition:', x + y);//addition
// consule.log('This is Subtraction:', x - y);//Subtraction
// consule.log('This is Multiplication:', x * y);//Multiplication
// consule.log('This is Division:', x / y);//Division

// if (condition)
//     if (True){
//         var a = 10;
//         let b = 20;
//         const c =30;
//         console.log("True");
//     }else{
// console.log("false");
//     }
// Object liters Array
// const People =[
//     {
//         id: 1,
//         fullname: "Pascual Harold",
//         age:21,
//     },
//     {
//         id:2,
//          fullname: "Pascual harsh",
//         age:22,
//     },
// {
//      id:3,
//          fullname: "Pascual arnold",
//         age:23,
// },

// ];

// console.log(People[0]);

//object literals
// example of class
// const person = {
//      fullname : "Harold",
//      lname : "Pascual",
//      age : 24,
//      favorite : ["Adubo","mlbb","kdrama","Humburger"],
//      hobbys: {
//         foods : "Adobo",
//         Game : "mllb",
//         Movie : "Kdrama",
//         Snack : "Humburger",

// }
// };
// console.log(person.frame + "" + personalbar.lname);

//const number = [1,10,3,40,5,69,79,8,90,10];
document.addEventListener("DOMContentLoaded", function() {
    const btnAboutme = document.getElementById('btn-aboutme');
    const divAboutme = document.getElementById('info');
    
    btnAboutme.addEventListener('click', function() {
        if(divAboutme.classList.contains('hide')) {
            divAboutme.classList.remove('hide');
            btnAboutme.textContent = "Show Less";
        } else {
            divAboutme.classList.add('hide');
            btnAboutme.textContent = "ABOUT ME";
        }
    });
});
