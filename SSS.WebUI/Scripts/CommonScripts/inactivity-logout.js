var inactivityTime = function () {
    var time;

    // Reset the timer on these events
    window.onload = resetTimer;
    document.onmousemove = resetTimer;
    document.onkeypress = resetTimer;

    function logout() {
        // Perform logout here
        window.location.href = "/Home/Logout";
    }

    function resetTimer() {
        clearTimeout(time);
        time = setTimeout(logout, 600000);
    }
};

window.onload = function () {
    inactivityTime(); // Start tracking inactivity
};
