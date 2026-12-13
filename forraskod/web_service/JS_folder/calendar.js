const calendar_btn = document.getElementById("calendar_btn")
const calendar_content = document.getElementById("calendar_content")
const calendar_div = document.getElementById("calendar_div")
/*const h5_Hint = document.querySelector("#calendar h5");*/

calendar_btn.onclick = async function(event) {
    event.preventDefault();

    if (calendar_content.innerHTML !== "" ) {
        setTimeout(() => {
            calendar_content.innerHTML = "";
        }, 500);
        calendar_content.classList.remove("open")
        calendar_btn.innerHTML = "Órarend megjelenítése";
        /*h5_Hint.innerHTML = "Bejelenkezés után érhető el a tartalom";*/
    } 
    else {
        calendar_content.classList.add("open")
        const response = await authPostFetch("./get_calendar.php", {
        });

        const data = await response.json();

        if (!data.success) {
            calendar_div.innerHTML = `<p class="error">Hiba történt az adatok lekérése során: ${data.error_msg}</p>`;
            return;
        }
        
        console.log(data.events);
        

        const calendarEl = document.getElementById("calendar_content");
        /*
        // Ez a tömb szimulálja az SQL lekérdezés után JSON-re alakított adatokat
        const sqlEvents = [
            {
            id: 1,
            title: 'Foglalva - Kovács Péter',
            start: '2026-08-24T10:00:00',
            end: '2026-08-24T11:30:00',
            color: '#ef4444' // Egyedi szín a foglalásnak
            },
            {
            id: 2,
            title: 'Foglalva - Nagy Anna',
            start: '2026-08-25T14:00:00',
            end: '2026-08-25T15:00:00',
            color: '#ef4444'
            },
            {
            id: 3,
            title: 'Karbantartás',
            start: '2026-08-26', // Egész napos esemény
            color: '#64748b'
            }
        ];*/
        
        const calendar = new FullCalendar.Calendar(calendarEl, {
            initialView: 'listYear',
            locale: 'hu',
            buttonText: {
                today:    'Ma',
                month:    'Hónap',
                week:     'Hét',
                list:     'Éves lista'
            },
            headerToolbar: {
                left: 'prev,next today',
                center: 'title',
                right: 'dayGridMonth,timeGridWeek,listYear'
            },
            views: {
                listWeek: {
                    // Ezzel egyértelmű idősávot jelenít meg a fejlécben (pl. "2026. febr. 2. – 8.")
                    titleFormat: { year: 'numeric', month: 'short', day: 'numeric' }
                }
            },    
            
            // --- READ-ONLY BEÁLLÍTÁSOK ---
            editable: false,              // Események mozgatásának és méretezésének tiltása
            selectable: false,            // Napok/idősávok kijelölésének tiltása
            eventStartEditable: false,    // Kezdési időpont áthúzásának tiltása
            eventDurationEditable: false, // Időtartam átméretezésének tiltása
            
            // Az SQL-ből származó adatokat ide adjuk át:
            events: data.events,

            // Opcionális: Rákattintáskor felugró információ (nem szerkeszthető)
            eventClick: function(inf) {
            alert('Esemény: ' + inf.event.start.toLocaleTimeString('hu-HU') + "-" + inf.event.end.toLocaleTimeString('hu-HU'));
            }
        });

        calendar.render();
        

        calendar_btn.innerHTML = "Elrejt"
        
        /*h5_Hint.innerHTML = ""*/
    }
}
