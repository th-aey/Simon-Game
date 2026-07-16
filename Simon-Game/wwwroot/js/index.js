var buttonColours = ["red", "blue", "green", "yellow"];

var gamePattern = [];
var userClickedPattern = [];

var started = false;
var level = 0;

function nextSequence() {
    userClickedPattern = [];
    level++;
    document.querySelector("#level-title").text("Level " + level);
    var randomNumber = Math.floor(Math.random() * 4);
    var randomChosenColour = buttonColours[randomNumber];
    gamePattern.push(randomChosenColour);

    document.querySelector("#" + randomChosenColour).fadeIn(100).fadeOut(100).fadeIn(100);
    //playSound(randomChosenColour);
}