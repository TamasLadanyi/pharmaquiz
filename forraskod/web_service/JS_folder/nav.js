/*----------------------------------------------------------------------------------------------------
  |||||||||||||||||||||||||||| Oldalváltás megvalósítása  | NAV menü |||||||||||||||||||||||||||||||||
  ----------------------------------------------------------------------------------------------------
  1 action: DOMContentLoaded -> set_display(savedSection)
  2 action: nav_link click -> set_display(sectionId)
  3 action (mobil screen): burger_btn click -> toggle menu & nav_link -> close menu
  function: set_display(elementId)
  */

window.addEventListener("DOMContentLoaded", function () {

    const savedSection = localStorage.getItem("section");

    if (savedSection === "exam_page") {
        localStorage.setItem("section", "login");
        set_display("login");
    } 
    else if (savedSection !== null) {
        set_display(savedSection);
    } 
    else {
        set_display("home");
    }
});


const nav_link = document.querySelector(".nav-links");


nav_link.addEventListener("click", function(event) {
    const link = event.target.closest("a"); // Megkeresi a legközelebbi <a> elemet, ami lehet maga az event.target vagy egy szülőelem
    if (!link) return;
    event.preventDefault();

    const href = link.getAttribute("href");

    if (href.startsWith("#topic-")) {
        const topicNumber = Number(href.replace("#topic-", ""));

        set_display("pharmacology_topics");
        localStorage.setItem("section", "pharmacology_topics");

        const cards = document.querySelectorAll(
        "#pharmacology_topics .downloads-container .flex-card"
        );

        const selectedCard = cards[topicNumber - 1];

        if (selectedCard) {
            cards.forEach(card => card.classList.remove("selected-card"));

            requestAnimationFrame(() =>
                selectedCard.scrollIntoView({
                    behavior: "smooth",
                    block: "center"
                })
            );

            selectedCard.classList.add("selected-card");

            setTimeout(() => {
                selectedCard.classList.remove("selected-card");
            }, 1500);

        } else {
        console.log("Nem található a kártya:", topicNumber);
        }

        return;
    }

    const sectionId = href.replace("#", "");
    set_display(sectionId);
    localStorage.setItem("section", sectionId);
        //console.log(localStorage);
});

function set_display(elementId) {
    document.getElementById(elementId).classList.add("active");
    const sections = document.querySelectorAll(".page");
    for (const section of sections) {
        if (section.id !== elementId) { 
            section.classList.remove("active"); 
        }
    }
} 

const burger_btn = document.getElementById("hamburgerBtn");

burger_btn.addEventListener("click", function() {
    nav_link.classList.toggle("open"); // a burger gomb-ra kinyilik a menü, vagy bezáródik
    burger_btn.textContent = nav_link.classList.contains("open") ? "✕" : "☰"; // conditional operatorral váltogatja a gombot
});

nav_link.addEventListener("click", function(event) {
    const link = event.target.closest("a");
    if (!link) return;

    // Ha a "Gyógyszertan témakörök" főgombra kattintottak:
    if (link.id === "nav_pharmacology" && nav_link.classList.contains("open")) {
        // Mobilon (amikor nyitva a hamburger menü) csak az almenüt nyitjuk!
        if (nav_link.classList.contains("open")) {
            link.parentElement.classList.toggle("open");
            link.blur();
            return;
        }
    }

    // 1. Desktop menü bezárása: leveszi a fókuszt, így a CSS :focus-within azonnal elengedi
    link.blur();
    if (document.activeElement) {
        document.activeElement.blur();
    }
    // 2. Mobil (burger) menü bezárása
    nav_link.classList.remove("open");
    burger_btn.textContent = "☰";
});

/*
nav_link.addEventListener("click", function(event) {
    // ---> ÉS IDE IS KELL BESZÚRNI (2. hely):
    const link = event.target.closest("a");
    if (!link) return;
    const href = link.getAttribute("href");
    if (!href || href === "#") return;

    // 2. Mobil (burger) menü bezárása
    nav_link.classList.remove("open");  // a menü bezáródik, ha valamelyik linkre kattintunk
});
*/

/*Elöző verzió:
Ez az első verzió, ahol minden gombra külön függvény van írva, ami megvalósítja az oldalváltást. Ez sok ismétlődő kódot eredményez, 
ezért később egy általánosabb megoldásra lett cserélve, ami a set_display() függvényben valósul meg

document.getElementById("home").style.display = "block";  // Első oldal megjelenítése alapértelmezetten

//gombok definiálása
const main_page_button = document.getElementById("nav-home");
const login_button = document.getElementById("nav-login");
const timetable_button = document.getElementById("nav-calendar");
const pharmacology_button = document.getElementById("nav-pharmacology");



//oldalak listázása egy tömbbe, array
const sections = document.querySelectorAll(".page");

//oldal váltást megvalósító függvények
main_page_button.onclick = function (){
    for (const section of sections) {
        let minden_masik = section.id !== "home";
        if (minden_masik) {
            section.style.display = "none";
        }
    }
    document.getElementById("home").style.display = "block";
}

login_button.onclick = function (){
    for (const section of sections) {
        let minden_masik = section.id !== "login";
        if (minden_masik) {
            section.style.display = "none";
        }
    }
    document.getElementById("login").style.display = "block";
}

timetable_button.onclick = function (){
    for (const section of sections) {
        let minden_masik = section.id !== "calendar";
        if (minden_masik) {
            section.style.display = "none";
        }
    }
    document.getElementById("calendar").style.display = "block";
}

pharmacology_button.onclick = function (){
    for (const section of sections) {
        let minden_masik = section.id !== "pharmacology_topics";
        if (minden_masik) {
            section.style.display = "none";
        }
    }
    document.getElementById("pharmacology_topics").style.display = "block";
}
*/