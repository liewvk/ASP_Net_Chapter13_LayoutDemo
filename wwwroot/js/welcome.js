const button = document.getElementById("greetButton");
const greeting = document.getElementById("greeting");

button.addEventListener("click", function () {
    greeting.textContent = "Welcome to Bright Learning!";
});
