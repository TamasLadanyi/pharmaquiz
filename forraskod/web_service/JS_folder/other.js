
//---------------------------- Letöltési linkek stílusának megváltoztatása, ha már egyszer rákattintottak. ----------------------------

const download_links = document.querySelectorAll(".download-links a");
console.dir(download_links)

// Betöltéskor alkalmazza a mentett stílusokat, elsőnek a localStrorage-ből olvassa be, hogy mely linkeket nyomták meg. Második fügvény az éppen aktuálisat menti, majd alkalmazza rá az új stílusokat. 
for (const link of download_links) {
    if (localStorage.getItem(link.href) === "clicked") {
        //console.dir(link)
        link.style.color = "#F5A623";
        link.innerHTML = link.innerHTML.substring(0, 3) + " letöltve";
    }

    link.onclick = function() {
        localStorage.setItem(link.href, "clicked"); // Mentés a localStorage-ba, hogy a linket megnyomták
        link.style.textDecoration = "line-through";
        link.style.color = "#F5A623";
    }
}

const clear_button = document.getElementById("clear_storage");
clear_button.onclick = function() {
    localStorage.clear(); // Törli a localStorage-t
    for (const link of download_links) {
        link.innerHTML = link.innerHTML.replace(" letöltve", "letöltés"); // Visszaállítja a link szövegét
        link.style.textDecoration = "none";
        link.style.backgroundColor = ""; // Visszaállítja az eredeti háttérszínt
        link.style.borderRadius = ""; // Visszaállítja az eredeti border-radius értékét
    }
}

console.dir(localStorage)