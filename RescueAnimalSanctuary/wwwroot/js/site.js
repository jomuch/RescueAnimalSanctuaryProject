(function () {
const themeToggle = document.getElementById('theme-toggle');
const currentTheme = localStorage.getItem('theme');

if (currentTheme) {
document.body.classList.add(currentTheme);
}

if (themeToggle) {
themeToggle.addEventListener('click', () => {
document.body.classList.toggle('dark-mode');

let theme = '';
if (document.body.classList.contains('dark-mode')) {
theme = 'dark-mode';
}
localStorage.setItem('theme', theme);
});
}
})();
