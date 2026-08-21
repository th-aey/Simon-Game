var buttonColours = ["red", "blue", "green", "yellow"];

var gamePattern = [];
var userClickedPattern = [];

var started = false;
var level = 0;

document.addEventListener("keydown", function () {
    if (!started) {
        //document.querySelector("#level-title").innerText = "Level " + level;
        nextSequence();
        started = true;
    }
});

document.querySelectorAll(".btn").forEach(button => {
    button.addEventListener("click", function () {
        var userChosenColour = this.id;  
        userClickedPattern.push(userChosenColour);

        playSound(userChosenColour);
        animatePress(userChosenColour);

        checkAnswer(userClickedPattern.length - 1);
    });
});

function nextSequence() {
    userClickedPattern = [];
    level++;
    document.querySelector("#level-title").innerText = "Level " + level;
    var randomNumber = Math.floor(Math.random() * 4);
    var randomChosenColour = buttonColours[randomNumber];
    gamePattern.push(randomChosenColour);

    flashButton(randomChosenColour);
    playSound(randomChosenColour);
}

function animatePress(currentColor) {
    document.querySelector("#" + currentColor).classList.add("pressed");
    setTimeout(function () {
        document.querySelector("#" + currentColor).classList.remove("pressed");
    }, 100);
}

function playSound(name) {
    var audio = new Audio("/sounds/" + name + ".mp3");
    audio.play();
}

function startOver() {
    level = 0;
    gamePattern = [];
    started = false;
}

function checkAnswer(currentLevel) {

    if (gamePattern[currentLevel] === userClickedPattern[currentLevel]) {
        if (userClickedPattern.length === gamePattern.length) {
            setTimeout(function () {
                nextSequence();
            }, 1000);
        }
    } else {
        playSound("wrong");
        document.querySelector("body").classList.add("game-over");
        document.querySelector("#level-title").innerText = "Game Over, Press Any Key to Restart";

        setTimeout(function () {
            document.querySelector("body").classList.remove("game-over");
        }, 200);

        // Highest level fully completed before the mistake.
        var levelReached = Math.max(0, level - 1);
        submitScore(playerName, levelReached);

        startOver();
    }
}

function flashButton(color) {
    const button = document.querySelector("#" + color);

    button.classList.add("flash");

    setTimeout(() => {
        button.classList.remove("flash");
    }, 300);
}

function submitScore(name, levelReached) {
    if (!name) {
        return;
    }
    document.ajax({
        url: "/Scores/Submit",
        method: "POST",
        contentType: "application/json",
        data: JSON.stringify({ playerName: name, levelReached: levelReached })
    });
}