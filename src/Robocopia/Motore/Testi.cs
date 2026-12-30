using System.Collections.Generic;

namespace Robocopia.Motore
{
    /// <summary>
    /// Tutti i testi del programma: italiano, inglese, spagnolo, francese, tedesco.
    /// {0}, {1}… sono valori inseriti dal programma; "|" separa singolare e plurale; "_" indica il tasto da usare con Alt.
    /// </summary>
    static class Testi
    {
        public static readonly Dictionary<string, string[]> Tutti = new Dictionary<string, string[]>
        {
            // ---------- Schermata iniziale ----------
            { "origine", new[] { "_Origine", "_Source", "_Origen", "_Source", "_Quelle" } },
            { "origine.aiuto", new[] {
                "Scegli o trascina qui la cartella da copiare",
                "Choose or drop the folder to copy here",
                "Elige o arrastra aquí la carpeta que quieres copiar",
                "Choisissez ou déposez ici le dossier à copier",
                "Zu kopierenden Ordner wählen oder hierher ziehen" } },
            { "destinazione", new[] { "_Destinazione", "_Destination", "_Destino", "_Destination", "_Ziel" } },
            { "destinazione.aiuto", new[] {
                "Scegli o trascina qui la cartella che riceve la copia",
                "Choose or drop the folder that receives the copy here",
                "Elige o arrastra aquí la carpeta que recibirá la copia",
                "Choisissez ou déposez ici le dossier de destination",
                "Zielordner für die Kopie wählen oder hierher ziehen" } },
            { "sfoglia", new[] { "Sfoglia…", "Browse…", "Examinar…", "Parcourir…", "Durchsuchen…" } },
            { "sfoglia.origine", new[] { "Sfoglia origine", "Browse for source", "Examinar origen", "Parcourir la source", "Quelle durchsuchen" } },
            { "sfoglia.destinazione", new[] { "Sfoglia destinazione", "Browse for destination", "Examinar destino", "Parcourir la destination", "Ziel durchsuchen" } },
            { "selettore.origine", new[] { "Cartella di origine", "Source folder", "Carpeta de origen", "Dossier source", "Quellordner" } },
            { "selettore.destinazione", new[] { "Cartella di destinazione", "Destination folder", "Carpeta de destino", "Dossier de destination", "Zielordner" } },
            { "predefinite", new[] { "_Ripristina predefinite", "_Reset to defaults", "_Restablecer opciones", "_Réinitialiser", "Zurück_setzen" } },
            { "lingua", new[] { "Lingua", "Language", "Idioma", "Langue", "Sprache" } },
            { "anteprima", new[] { "Ante_prima", "_Preview", "_Vista previa", "_Aperçu", "_Vorschau" } },
            { "anteprima.aiuto", new[] {
                "Mostra che cosa verrebbe copiato, senza toccare alcun file",
                "Shows what would be copied, without touching any file",
                "Muestra qué se copiaría, sin tocar ningún archivo",
                "Montre ce qui serait copié, sans toucher à aucun fichier",
                "Zeigt, was kopiert würde, ohne Dateien zu verändern" } },
            { "avvia.copia", new[] { "Avvia copia", "Start copy", "Iniciar copia", "Lancer la copie", "Kopieren starten" } },
            { "avvia.sposta", new[] { "Sposta i file…", "Move files…", "Mover archivos…", "Déplacer…", "Verschieben…" } },
            { "cartella", new[] {
                "Copia anche la cartella, non solo il contenuto",
                "Copy the folder itself, not just its contents",
                "Copiar también la carpeta, no solo su contenido",
                "Copier aussi le dossier, pas seulement son contenu",
                "Auch den Ordner selbst kopieren, nicht nur den Inhalt" } },
            { "cartella.dove", new[] {
                "I file finiranno in {0}", "Files will go to {0}", "Los archivos irán a {0}", "Les fichiers iront dans {0}", "Die Dateien landen in {0}" } },
            { "cartella.si", new[] {
                "In destinazione viene creata una cartella con lo stesso nome",
                "A folder with the same name is created in the destination",
                "En el destino se crea una carpeta con el mismo nombre",
                "Un dossier du même nom est créé dans la destination",
                "Im Ziel wird ein Ordner mit demselben Namen erstellt" } },
            { "cartella.no", new[] {
                "I file finiscono direttamente nella destinazione",
                "Files go directly into the destination",
                "Los archivos van directamente al destino",
                "Les fichiers vont directement dans la destination",
                "Die Dateien landen direkt im Ziel" } },
            { "recenti", new[] { "Solo più recenti", "Only newer files", "Solo los más recientes", "Seulement les plus récents", "Nur neuere Dateien" } },
            { "recenti.nota", new[] {
                "Non sostituisce i file più nuovi già in destinazione",
                "Does not replace newer files already in the destination",
                "No sustituye los archivos más nuevos que ya están en el destino",
                "Ne remplace pas les fichiers plus récents déjà dans la destination",
                "Ersetzt keine neueren Dateien, die schon im Ziel liegen" } },
            { "sposta", new[] { "Sposta invece di copiare", "Move instead of copy", "Mover en lugar de copiar", "Déplacer au lieu de copier", "Verschieben statt kopieren" } },
            { "sposta.nota", new[] {
                "Elimina dall'origine i file copiati. Chiede sempre conferma",
                "Deletes copied files from the source. Always asks first",
                "Elimina del origen los archivos copiados. Siempre pide confirmación",
                "Supprime de la source les fichiers copiés. Demande toujours confirmation",
                "Löscht kopierte Dateien aus der Quelle. Fragt immer nach" } },
            { "spegni", new[] { "Spegni il PC alla fine", "Shut down the PC when done", "Apagar el PC al terminar", "Éteindre le PC à la fin", "PC danach herunterfahren" } },
            { "spegni.nota", new[] {
                "Solo se tutto è stato copiato", "Only if everything was copied", "Solo si se ha copiado todo", "Seulement si tout a été copié", "Nur wenn alles kopiert wurde" } },
            { "altre", new[] { "Altre opzioni", "More options", "Más opciones", "Autres options", "Weitere Optionen" } },
            { "altre.nota", new[] {
                "Sottocartelle, tentativi, esclusioni, menu del tasto destro",
                "Subfolders, retries, exclusions, right-click menu",
                "Subcarpetas, reintentos, exclusiones, menú contextual",
                "Sous-dossiers, tentatives, exclusions, menu contextuel",
                "Unterordner, Wiederholungen, Ausschlüsse, Kontextmenü" } },
            { "sottocartelle", new[] { "Includi le sottocartelle", "Include subfolders", "Incluir las subcarpetas", "Inclure les sous-dossiers", "Unterordner einschließen" } },
            { "sottocartelle.nota", new[] { "Anche quelle vuote", "Including empty ones", "También las vacías", "Même les dossiers vides", "Auch leere" } },
            { "giunzioni", new[] {
                "Salta i collegamenti ad altre cartelle", "Skip links to other folders", "Omitir los enlaces a otras carpetas",
                "Ignorer les liens vers d'autres dossiers", "Verknüpfungen zu anderen Ordnern überspringen" } },
            { "giunzioni.nota", new[] {
                "Evita copie doppie o senza fine attraverso le junction",
                "Avoids duplicate or endless copies through junctions",
                "Evita copias duplicadas o sin fin a través de las junctions",
                "Évite les copies en double ou sans fin à travers les jonctions",
                "Verhindert doppelte oder endlose Kopien über Junctions" } },
            { "parallelo", new[] { "Copia 8 file alla volta", "Copy 8 files at a time", "Copiar 8 archivos a la vez", "Copier 8 fichiers à la fois", "8 Dateien gleichzeitig kopieren" } },
            { "parallelo.nota", new[] {
                "Utile con molti file piccoli in rete", "Useful for many small files over a network", "Útil con muchos archivos pequeños en red",
                "Utile pour beaucoup de petits fichiers en réseau", "Nützlich bei vielen kleinen Dateien im Netzwerk" } },
            { "riprova.1", new[] { "Se un file dà errore, riprova", "If a file fails, retry", "Si un archivo falla, reintentar", "Si un fichier échoue, réessayer", "Bei Dateifehlern" } },
            { "riprova.2", new[] { "volte, aspettando", "times, waiting", "veces, esperando", "fois, en attendant", "Mal wiederholen, jeweils nach" } },
            { "riprova.3", new[] { "secondi", "seconds", "segundos", "secondes", "Sekunden" } },
            { "sistema", new[] {
                "Escludi Thumbs.db e desktop.ini", "Exclude Thumbs.db and desktop.ini", "Excluir Thumbs.db y desktop.ini",
                "Exclure Thumbs.db et desktop.ini", "Thumbs.db und desktop.ini ausschließen" } },
            { "sistema.nota", new[] { "File di servizio di Windows", "Windows housekeeping files", "Archivos auxiliares de Windows", "Fichiers de service de Windows", "Hilfsdateien von Windows" } },
            { "escludi.cartelle", new[] { "Altre cartelle da escludere", "Other folders to exclude", "Otras carpetas que excluir", "Autres dossiers à exclure", "Weitere Ordner ausschließen" } },
            { "escludi.cartelle.aiuto", new[] {
                "Vecchi backup; node_modules", "Old backups; node_modules", "Copias antiguas; node_modules", "Anciennes sauvegardes; node_modules", "Alte Backups; node_modules" } },
            { "escludi.file", new[] { "Altri file da escludere", "Other files to exclude", "Otros archivos que excluir", "Autres fichiers à exclure", "Weitere Dateien ausschließen" } },
            { "escludi.file.aiuto", new[] {
                "*.tmp; *.bak; appunti vecchi.txt", "*.tmp; *.bak; old notes.txt", "*.tmp; *.bak; notas antiguas.txt", "*.tmp; *.bak; vieilles notes.txt", "*.tmp; *.bak; alte Notizen.txt" } },
            { "comando", new[] { "Comando che verrà eseguito", "Command that will be run", "Comando que se ejecutará", "Commande qui sera exécutée", "Befehl, der ausgeführt wird" } },

            // ---------- Menu del tasto destro ----------
            { "menu", new[] { "Menu del tasto destro", "Right-click menu", "Menú contextual", "Menu contextuel", "Kontextmenü" } },
            { "menu.voce", new[] { "Copia con Robocopia…", "Copy with Robocopia…", "Copiar con Robocopia…", "Copier avec Robocopia…", "Mit Robocopia kopieren…" } },
            { "menu.assente", new[] { "Voce non installata", "Entry not installed", "Entrada no instalada", "Entrée non installée", "Eintrag nicht installiert" } },
            { "menu.presente", new[] {
                "Installata: la trovi in Mostra altre opzioni",
                "Installed: find it under Show more options",
                "Instalada: está en Mostrar más opciones",
                "Installée : elle se trouve dans Afficher plus d'options",
                "Installiert: zu finden unter Weitere Optionen anzeigen" } },
            { "menu.altrove", new[] {
                "La voce apre una copia di Robocopia in un'altra posizione",
                "The entry opens a copy of Robocopia in another location",
                "La entrada abre una copia de Robocopia en otra ubicación",
                "L'entrée ouvre une copie de Robocopia située ailleurs",
                "Der Eintrag öffnet eine Kopie von Robocopia an einem anderen Ort" } },
            { "menu.aggiungi", new[] { "Aggiungi", "Add", "Añadir", "Ajouter", "Hinzufügen" } },
            { "menu.aggiorna", new[] { "Aggiorna", "Update", "Actualizar", "Mettre à jour", "Aktualisieren" } },
            { "menu.rimuovi", new[] { "Rimuovi", "Remove", "Quitar", "Supprimer", "Entfernen" } },
            { "menu.errore", new[] {
                "Windows non ha permesso la modifica del menu.\n{0}",
                "Windows did not allow the menu to be changed.\n{0}",
                "Windows no ha permitido modificar el menú.\n{0}",
                "Windows n'a pas autorisé la modification du menu.\n{0}",
                "Windows hat die Änderung des Menüs nicht zugelassen.\n{0}" } },

            // ---------- Avanzamento ----------
            { "analisi", new[] { "Analisi delle cartelle…", "Scanning folders…", "Analizando las carpetas…", "Analyse des dossiers…", "Ordner werden untersucht…" } },
            { "trovati", new[] {
                "{0} file trovato finora|{0} file trovati finora",
                "{0} file found so far|{0} files found so far",
                "{0} archivo encontrado hasta ahora|{0} archivos encontrados hasta ahora",
                "{0} fichier trouvé jusqu'ici|{0} fichiers trouvés jusqu'ici",
                "Bisher {0} Datei gefunden|Bisher {0} Dateien gefunden" } },
            { "attesa", new[] { "In attesa di conferma", "Waiting for confirmation", "Esperando confirmación", "En attente de confirmation", "Warten auf Bestätigung" } },
            { "da.copiare", new[] {
                "{0} file da copiare, {1}.|{0} file da copiare, {1}.",
                "{0} file to copy, {1}.|{0} files to copy, {1}.",
                "{0} archivo por copiar, {1}.|{0} archivos por copiar, {1}.",
                "{0} fichier à copier, {1}.|{0} fichiers à copier, {1}.",
                "{0} Datei zu kopieren, {1}.|{0} Dateien zu kopieren, {1}." } },
            { "da.spostare", new[] {
                "{0} file da spostare, {1}.|{0} file da spostare, {1}.",
                "{0} file to move, {1}.|{0} files to move, {1}.",
                "{0} archivo por mover, {1}.|{0} archivos por mover, {1}.",
                "{0} fichier à déplacer, {1}.|{0} fichiers à déplacer, {1}.",
                "{0} Datei zu verschieben, {1}.|{0} Dateien zu verschieben, {1}." } },
            { "in.corso.copia", new[] { "Copia in corso…", "Copying…", "Copiando…", "Copie en cours…", "Wird kopiert…" } },
            { "in.corso.sposta", new[] { "Spostamento in corso…", "Moving…", "Moviendo…", "Déplacement en cours…", "Wird verschoben…" } },
            { "annullamento", new[] { "Annullamento in corso…", "Cancelling…", "Cancelando…", "Annulation en cours…", "Wird abgebrochen…" } },
            { "avanzamento", new[] { "Avanzamento", "Progress", "Progreso", "Progression", "Fortschritt" } },
            { "file", new[] { "File", "Files", "Archivos", "Fichiers", "Dateien" } },
            { "dati", new[] { "Dati", "Data", "Datos", "Données", "Daten" } },
            { "tempo", new[] { "Tempo rimanente", "Time left", "Tiempo restante", "Temps restant", "Verbleibende Zeit" } },
            { "x.di.y", new[] { "{0} di {1}", "{0} of {1}", "{0} de {1}", "{0} sur {1}", "{0} von {1}" } },
            { "percento", new[] { "{0}%", "{0}%", "{0} %", "{0} %", "{0} %" } },
            { "circa", new[] { "circa {0}", "about {0}", "unos {0}", "environ {0}", "etwa {0}" } },
            { "calcolo", new[] { "calcolo in corso…", "calculating…", "calculando…", "calcul en cours…", "wird berechnet…" } },
            { "unita", new[] { "byte|KB|MB|GB|TB", "bytes|KB|MB|GB|TB", "bytes|KB|MB|GB|TB", "octets|Ko|Mo|Go|To", "Byte|KB|MB|GB|TB" } },

            // ---------- Anteprima ----------
            { "ante.nessuno", new[] { "Nessun file da copiare", "No files to copy", "No hay archivos que copiar", "Aucun fichier à copier", "Keine Dateien zu kopieren" } },
            { "ante.titolo", new[] {
                "Anteprima: {0} file da copiare, {1}|Anteprima: {0} file da copiare, {1}",
                "Preview: {0} file to copy, {1}|Preview: {0} files to copy, {1}",
                "Vista previa: {0} archivo por copiar, {1}|Vista previa: {0} archivos por copiar, {1}",
                "Aperçu : {0} fichier à copier, {1}|Aperçu : {0} fichiers à copier, {1}",
                "Vorschau: {0} Datei zu kopieren, {1}|Vorschau: {0} Dateien zu kopieren, {1}" } },
            { "ante.intatti", new[] {
                "Nessun file è stato toccato.", "No file has been touched.", "No se ha tocado ningún archivo.", "Aucun fichier n'a été touché.", "Es wurde keine Datei verändert." } },
            { "ante.sostituiti", new[] {
                "In destinazione ne verrebbe sostituito {0}.|In destinazione ne verrebbero sostituiti {0}.",
                "{0} would be replaced in the destination.|{0} would be replaced in the destination.",
                "En el destino se sustituiría {0}.|En el destino se sustituirían {0}.",
                "{0} serait remplacé dans la destination.|{0} seraient remplacés dans la destination.",
                "Im Ziel würde {0} ersetzt.|Im Ziel würden {0} ersetzt." } },
            { "ante.recenti", new[] {
                "Attenzione: {0} file in destinazione è più recente dell'originale.|Attenzione: {0} file in destinazione sono più recenti degli originali.",
                "Warning: {0} file in the destination is newer than the original.|Warning: {0} files in the destination are newer than the originals.",
                "Atención: {0} archivo del destino es más reciente que el original.|Atención: {0} archivos del destino son más recientes que los originales.",
                "Attention : {0} fichier de la destination est plus récent que l'original.|Attention : {0} fichiers de la destination sont plus récents que les originaux.",
                "Achtung: {0} Datei im Ziel ist neuer als das Original.|Achtung: {0} Dateien im Ziel sind neuer als die Originale." } },
            { "stato.nuovo", new[] { "Nuovo, {0}", "New, {0}", "Nuevo, {0}", "Nouveau, {0}", "Neu, {0}" } },
            { "stato.sostituisce", new[] {
                "Sostituisce quello in destinazione, {0}", "Replaces the one in the destination, {0}", "Sustituye al del destino, {0}",
                "Remplace celui de la destination, {0}", "Ersetzt die Datei im Ziel, {0}" } },
            { "stato.meta", new[] {
                "Rifà un file rimasto a metà, {0}", "Redoes a half-copied file, {0}", "Rehace un archivo copiado a medias, {0}",
                "Refait un fichier copié à moitié, {0}", "Kopiert eine halbfertige Datei neu, {0}" } },
            { "stato.recente", new[] {
                "Sostituisce un file PIÙ RECENTE, {0}", "Replaces a NEWER file, {0}", "Sustituye un archivo MÁS RECIENTE, {0}",
                "Remplace un fichier PLUS RÉCENT, {0}", "Ersetzt eine NEUERE Datei, {0}" } },
            { "ante.primi", new[] { "Primi {0} file", "First {0} files", "Primeros {0} archivos", "{0} premiers fichiers", "Die ersten {0} Dateien" } },
            { "ante.elenco", new[] { "Che cosa succede", "What happens", "Qué ocurre", "Ce qui se passe", "Was passiert" } },

            // ---------- Domande ----------
            { "chiedi.recenti", new[] {
                "Conservare i file più recenti?", "Keep the newer files?", "¿Conservar los archivos más recientes?", "Conserver les fichiers les plus récents ?", "Neuere Dateien behalten?" } },
            { "chiedi.recenti.testo", new[] {
                "{0} file in destinazione è più recente dell'originale e verrebbe sovrascritto con una versione più vecchia.|{0} file in destinazione sono più recenti degli originali e verrebbero sovrascritti con versioni più vecchie.",
                "{0} file in the destination is newer than the original and would be overwritten with an older version.|{0} files in the destination are newer than the originals and would be overwritten with older versions.",
                "{0} archivo del destino es más reciente que el original y se sobrescribiría con una versión más antigua.|{0} archivos del destino son más recientes que los originales y se sobrescribirían con versiones más antiguas.",
                "{0} fichier de la destination est plus récent que l'original et serait écrasé par une version plus ancienne.|{0} fichiers de la destination sont plus récents que les originaux et seraient écrasés par des versions plus anciennes.",
                "{0} Datei im Ziel ist neuer als das Original und würde mit einer älteren Version überschrieben.|{0} Dateien im Ziel sind neuer als die Originale und würden mit älteren Versionen überschrieben." } },
            { "conserva", new[] { "Conserva i più recenti", "Keep newer files", "Conservar los más recientes", "Conserver les plus récents", "Neuere behalten" } },
            { "sovrascrivi", new[] { "Sovrascrivi", "Overwrite", "Sobrescribir", "Écraser", "Überschreiben" } },
            { "annulla.semplice", new[] { "Annulla", "Cancel", "Cancelar", "Annuler", "Abbrechen" } },
            { "chiedi.sposta", new[] {
                "Spostare {0} file?|Spostare {0} file?", "Move {0} file?|Move {0} files?", "¿Mover {0} archivo?|¿Mover {0} archivos?",
                "Déplacer {0} fichier ?|Déplacer {0} fichiers ?", "{0} Datei verschieben?|{0} Dateien verschieben?" } },
            { "chiedi.sposta.testo", new[] {
                "Da {0}\na {1} ({2}).\n\nOgni file viene eliminato dall'origine dopo essere stato copiato. Le cartelle vuote e i file saltati restano nell'origine.",
                "From {0}\nto {1} ({2}).\n\nEach file is deleted from the source after being copied. Empty folders and skipped files stay in the source.",
                "De {0}\na {1} ({2}).\n\nCada archivo se elimina del origen después de copiarse. Las carpetas vacías y los archivos omitidos se quedan en el origen.",
                "De {0}\nvers {1} ({2}).\n\nChaque fichier est supprimé de la source après avoir été copié. Les dossiers vides et les fichiers ignorés restent dans la source.",
                "Von {0}\nnach {1} ({2}).\n\nJede Datei wird nach dem Kopieren aus der Quelle gelöscht. Leere Ordner und übersprungene Dateien bleiben in der Quelle." } },
            { "sposta.conferma", new[] { "Sposta", "Move", "Mover", "Déplacer", "Verschieben" } },
            { "chiedi.interrompi", new[] { "Interrompere l'operazione?", "Stop the operation?", "¿Interrumpir la operación?", "Interrompre l'opération ?", "Vorgang abbrechen?" } },
            { "chiedi.interrompi.testo", new[] {
                "C'è un'operazione in corso. I file già copiati restano in destinazione.",
                "An operation is in progress. Files already copied stay in the destination.",
                "Hay una operación en curso. Los archivos ya copiados se quedan en el destino.",
                "Une opération est en cours. Les fichiers déjà copiés restent dans la destination.",
                "Ein Vorgang läuft gerade. Bereits kopierte Dateien bleiben im Ziel." } },
            { "interrompi", new[] { "Interrompi e chiudi", "Stop and close", "Interrumpir y cerrar", "Interrompre et fermer", "Abbrechen und schließen" } },
            { "continua", new[] { "Continua", "Continue", "Continuar", "Continuer", "Fortsetzen" } },
            { "attenzione", new[] { "Attenzione", "Warning", "Atención", "Attention", "Achtung" } },
            { "capito", new[] { "Ho capito", "Got it", "Entendido", "J'ai compris", "Verstanden" } },

            // ---------- Riepilogo ----------
            { "copia.riuscita", new[] { "Copia riuscita", "Copy completed", "Copia completada", "Copie réussie", "Kopieren erfolgreich" } },
            { "copia.errori", new[] { "Copia completata con errori", "Copy completed with errors", "Copia completada con errores", "Copie terminée avec des erreurs", "Kopieren mit Fehlern abgeschlossen" } },
            { "copia.annullata", new[] { "Copia annullata", "Copy cancelled", "Copia cancelada", "Copie annulée", "Kopieren abgebrochen" } },
            { "copia.fallita", new[] { "Copia non riuscita", "Copy failed", "La copia ha fallado", "Échec de la copie", "Kopieren fehlgeschlagen" } },
            { "sposta.riuscita", new[] { "Spostamento riuscito", "Move completed", "Archivos movidos", "Déplacement réussi", "Verschieben erfolgreich" } },
            { "sposta.errori", new[] {
                "Spostamento completato con errori", "Move completed with errors", "Archivos movidos con errores", "Déplacement terminé avec des erreurs", "Verschieben mit Fehlern abgeschlossen" } },
            { "sposta.annullata", new[] { "Spostamento annullato", "Move cancelled", "Operación de mover cancelada", "Déplacement annulé", "Verschieben abgebrochen" } },
            { "sposta.fallita", new[] { "Spostamento non riuscito", "Move failed", "No se han podido mover los archivos", "Échec du déplacement", "Verschieben fehlgeschlagen" } },
            { "copiati", new[] {
                "{0} file copiato{1} in {2}.|{0} file copiati{1} in {2}.",
                "{0} file copied{1} in {2}.|{0} files copied{1} in {2}.",
                "{0} archivo copiado{1} en {2}.|{0} archivos copiados{1} en {2}.",
                "{0} fichier copié{1} en {2}.|{0} fichiers copiés{1} en {2}.",
                "{0} Datei kopiert{1} in {2}.|{0} Dateien kopiert{1} in {2}." } },
            { "spostati", new[] {
                "{0} file spostato{1} in {2}.|{0} file spostati{1} in {2}.",
                "{0} file moved{1} in {2}.|{0} files moved{1} in {2}.",
                "{0} archivo movido{1} en {2}.|{0} archivos movidos{1} en {2}.",
                "{0} fichier déplacé{1} en {2}.|{0} fichiers déplacés{1} en {2}.",
                "{0} Datei verschoben{1} in {2}.|{0} Dateien verschoben{1} in {2}." } },
            { "saltati", new[] {
                "{0} file saltato: già uguale, escluso o più recente in destinazione.|{0} file saltati: già uguali, esclusi o più recenti in destinazione.",
                "{0} file skipped: already identical, excluded or newer in the destination.|{0} files skipped: already identical, excluded or newer in the destination.",
                "{0} archivo omitido: ya era igual, está excluido o es más reciente en el destino.|{0} archivos omitidos: ya eran iguales, están excluidos o son más recientes en el destino.",
                "{0} fichier ignoré : déjà identique, exclu ou plus récent dans la destination.|{0} fichiers ignorés : déjà identiques, exclus ou plus récents dans la destination.",
                "{0} Datei übersprungen: bereits identisch, ausgeschlossen oder im Ziel neuer.|{0} Dateien übersprungen: bereits identisch, ausgeschlossen oder im Ziel neuer." } },
            { "falliti", new[] {
                "{0} elemento non riuscito: vedi l'elenco qui sotto.|{0} elementi non riusciti: vedi l'elenco qui sotto.",
                "{0} item failed: see the list below.|{0} items failed: see the list below.",
                "{0} elemento ha fallado: consulta la lista de abajo.|{0} elementos han fallado: consulta la lista de abajo.",
                "{0} élément en échec : voir la liste ci-dessous.|{0} éléments en échec : voir la liste ci-dessous.",
                "{0} Element fehlgeschlagen: siehe Liste unten.|{0} Elemente fehlgeschlagen: siehe Liste unten." } },
            { "recuperati", new[] {
                "{0} elemento riuscito dopo un nuovo tentativo.|{0} elementi riusciti dopo un nuovo tentativo.",
                "{0} item succeeded after a retry.|{0} items succeeded after a retry.",
                "{0} elemento copiado tras un nuevo intento.|{0} elementos copiados tras un nuevo intento.",
                "{0} élément réussi après une nouvelle tentative.|{0} éléments réussis après une nouvelle tentative.",
                "{0} Element nach erneutem Versuch erfolgreich.|{0} Elemente nach erneutem Versuch erfolgreich." } },
            { "riparte", new[] {
                "Ripetendo la copia si riparte dai file mancanti.", "Run the copy again to continue with the missing files.", "Si repites la copia, continuará con los archivos que faltan.",
                "En relançant la copie, elle reprend aux fichiers manquants.", "Beim erneuten Kopieren geht es mit den fehlenden Dateien weiter." } },
            { "resta.acceso", new[] {
                "Il PC resta acceso perché la copia non è andata a buon fine.", "The PC stays on because the copy did not complete successfully.", "El PC sigue encendido porque la copia no ha terminado bien.",
                "Le PC reste allumé car la copie n'a pas abouti.", "Der PC bleibt an, weil das Kopieren nicht erfolgreich war." } },
            { "elenco.falliti", new[] { "File non riusciti", "Failed files", "Archivos con errores", "Fichiers en échec", "Fehlgeschlagene Dateien" } },
            { "op.fallita", new[] { "Operazione non riuscita", "Operation failed", "La operación ha fallado", "Échec de l'opération", "Vorgang fehlgeschlagen" } },
            { "indietro", new[] { "_Indietro", "_Back", "_Atrás", "_Retour", "_Zurück" } },
            { "annulla", new[] { "A_nnulla", "_Cancel", "_Cancelar", "A_nnuler", "_Abbrechen" } },
            { "apri.registro", new[] { "Apri _registro", "Open _log", "Abrir _registro", "Ouvrir le _journal", "_Protokoll öffnen" } },
            { "copia.elenco", new[] { "_Copia elenco", "Copy l_ist", "Copiar _lista", "_Copier la liste", "_Liste kopieren" } },

            // ---------- Spegnimento ----------
            { "spegne.tra", new[] {
                "Il PC si spegne tra {0} secondo.|Il PC si spegne tra {0} secondi.",
                "The PC will shut down in {0} second.|The PC will shut down in {0} seconds.",
                "El PC se apagará en {0} segundo.|El PC se apagará en {0} segundos.",
                "Le PC s'éteint dans {0} seconde.|Le PC s'éteint dans {0} secondes.",
                "Der PC fährt in {0} Sekunde herunter.|Der PC fährt in {0} Sekunden herunter." } },
            { "spegne.annulla", new[] { "Annulla spegnimento", "Cancel shutdown", "Cancelar apagado", "Annuler l'arrêt", "Nicht herunterfahren" } },
            { "spegne.errore", new[] {
                "Impossibile spegnere il PC.\n{0}", "Could not shut down the PC.\n{0}", "No se ha podido apagar el PC.\n{0}", "Impossible d'éteindre le PC.\n{0}", "Der PC konnte nicht heruntergefahren werden.\n{0}" } },

            // ---------- Avvisi ----------
            { "una.cartella", new[] {
                "Trascina una sola cartella, non un file.", "Drop a single folder, not a file.", "Arrastra una sola carpeta, no un archivo.", "Déposez un seul dossier, pas un fichier.", "Bitte einen einzelnen Ordner ablegen, keine Datei." } },
            { "registro.errore", new[] {
                "Impossibile aprire il registro.\n{0}", "Could not open the log.\n{0}", "No se ha podido abrir el registro.\n{0}", "Impossible d'ouvrir le journal.\n{0}", "Das Protokoll konnte nicht geöffnet werden.\n{0}" } },
            { "appunti.occupati", new[] {
                "Gli appunti sono occupati da un altro programma: riprova.", "The clipboard is in use by another program: try again.", "Otro programa está usando el portapapeles: inténtalo de nuevo.",
                "Le presse-papiers est utilisé par un autre programme : réessayez.", "Die Zwischenablage wird von einem anderen Programm verwendet: bitte erneut versuchen." } },
            { "num.tentativi", new[] {
                "Scrivi un numero da 0 a 999 per i tentativi.", "Enter a number from 0 to 999 for the retries.", "Escribe un número de 0 a 999 para los reintentos.",
                "Saisissez un nombre de 0 à 999 pour les tentatives.", "Geben Sie für die Wiederholungen eine Zahl von 0 bis 999 ein." } },
            { "num.attesa", new[] {
                "Scrivi un numero da 0 a 999 per i secondi di attesa.", "Enter a number from 0 to 999 for the seconds to wait.", "Escribe un número de 0 a 999 para los segundos de espera.",
                "Saisissez un nombre de 0 à 999 pour les secondes d'attente.", "Geben Sie für die Wartezeit eine Zahl von 0 bis 999 ein." } },

            // ---------- Percorsi: {0} è "campo.origine" o "campo.destinazione" ----------
            { "campo.origine", new[] { "origine", "source", "origen", "la source", "Quelle" } },
            { "campo.destinazione", new[] { "destinazione", "destination", "destino", "la destination", "Ziel" } },
            { "perc.manca", new[] {
                "Indica la cartella di {0}.", "Choose the {0} folder.", "Indica la carpeta de {0}.", "Indiquez le dossier de {0}.", "Geben Sie unter „{0}“ einen Ordner an." } },
            { "perc.prefisso", new[] {
                "Il percorso di {0} non può iniziare con \\\\?\\ o \\\\.\\.", "The {0} path cannot start with \\\\?\\ or \\\\.\\.", "La ruta de {0} no puede empezar por \\\\?\\ o \\\\.\\.",
                "Le chemin de {0} ne peut pas commencer par \\\\?\\ ou \\\\.\\.", "Der Pfad unter „{0}“ darf nicht mit \\\\?\\ oder \\\\.\\ beginnen." } },
            { "perc.caratteri", new[] {
                "Il percorso di {0} contiene caratteri non ammessi.", "The {0} path contains invalid characters.", "La ruta de {0} contiene caracteres no permitidos.",
                "Le chemin de {0} contient des caractères non autorisés.", "Der Pfad unter „{0}“ enthält unzulässige Zeichen." } },
            { "perc.rete", new[] {
                "Il percorso di rete di {0} deve avere la forma \\\\server\\condivisione.", "The {0} network path must look like \\\\server\\share.", "La ruta de red de {0} debe tener la forma \\\\servidor\\recurso.",
                "Le chemin réseau de {0} doit avoir la forme \\\\serveur\\partage.", "Der Netzwerkpfad unter „{0}“ muss die Form \\\\Server\\Freigabe haben." } },
            { "perc.completo", new[] {
                "Scrivi il percorso completo di {0}, per esempio D:\\Backup.", "Enter the full {0} path, for example D:\\Backup.", "Escribe la ruta completa de {0}, por ejemplo D:\\Backup.",
                "Saisissez le chemin complet de {0}, par exemple D:\\Backup.", "Geben Sie unter „{0}“ den vollständigen Pfad ein, zum Beispiel D:\\Backup." } },
            { "perc.invalido", new[] {
                "Il percorso di {0} non è valido.", "The {0} path is not valid.", "La ruta de {0} no es válida.", "Le chemin de {0} n'est pas valide.", "Der Pfad unter „{0}“ ist ungültig." } },
            { "ver.origine", new[] {
                "La cartella di origine non esiste o non è raggiungibile:\n{0}", "The source folder does not exist or cannot be reached:\n{0}", "La carpeta de origen no existe o no está accesible:\n{0}",
                "Le dossier source n'existe pas ou est inaccessible :\n{0}", "Der Quellordner existiert nicht oder ist nicht erreichbar:\n{0}" } },
            { "ver.file", new[] {
                "La destinazione è un file, non una cartella:\n{0}", "The destination is a file, not a folder:\n{0}", "El destino es un archivo, no una carpeta:\n{0}",
                "La destination est un fichier, pas un dossier :\n{0}", "Das Ziel ist eine Datei, kein Ordner:\n{0}" } },
            { "ver.stessa", new[] {
                "Origine e destinazione sono la stessa cartella.", "Source and destination are the same folder.", "El origen y el destino son la misma carpeta.",
                "La source et la destination sont le même dossier.", "Quelle und Ziel sind derselbe Ordner." } },
            { "ver.dentro", new[] {
                "La destinazione si trova dentro l'origine: la copia includerebbe sé stessa.\nScegli una destinazione esterna.",
                "The destination is inside the source: the copy would include itself.\nChoose a destination outside it.",
                "El destino está dentro del origen: la copia se incluiría a sí misma.\nElige un destino externo.",
                "La destination se trouve dans la source : la copie s'inclurait elle-même.\nChoisissez une destination extérieure.",
                "Das Ziel liegt innerhalb der Quelle: Die Kopie würde sich selbst enthalten.\nWählen Sie ein Ziel außerhalb." } },
            { "ver.sovrascrive", new[] {
                "Con queste cartelle la copia sovrascriverebbe file dell'origine.\nScegli un'altra destinazione.",
                "With these folders the copy would overwrite files in the source.\nChoose another destination.",
                "Con estas carpetas la copia sobrescribiría archivos del origen.\nElige otro destino.",
                "Avec ces dossiers, la copie écraserait des fichiers de la source.\nChoisissez une autre destination.",
                "Mit diesen Ordnern würde die Kopie Dateien der Quelle überschreiben.\nWählen Sie ein anderes Ziel." } },
            { "ver.disco", new[] {
                "Il disco di destinazione {0} non è disponibile.", "The destination drive {0} is not available.", "La unidad de destino {0} no está disponible.",
                "Le disque de destination {0} n'est pas disponible.", "Das Ziellaufwerk {0} ist nicht verfügbar." } },

            // ---------- Esclusioni e comando: {0} è "tra.cartelle" o "tra.file" ----------
            { "tra.cartelle", new[] { "le cartelle da escludere", "the folders to exclude", "las carpetas que excluir", "les dossiers à exclure", "Weitere Ordner ausschließen" } },
            { "tra.file", new[] { "i file da escludere", "the files to exclude", "los archivos que excluir", "les fichiers à exclure", "Weitere Dateien ausschließen" } },
            { "escl.invalido", new[] {
                "Nome non valido tra {0}: {1}", "Invalid name among {0}: {1}", "Nombre no válido entre {0}: {1}", "Nom non valide parmi {0} : {1}", "Ungültiger Name unter „{0}“: {1}" } },
            { "escl.tutto", new[] {
                "\"{1}\" tra {0} escluderebbe tutto.", "\"{1}\" among {0} would exclude everything.", "\"{1}\" entre {0} lo excluiría todo.",
                "\"{1}\" parmi {0} exclurait tout.", "\"{1}\" unter „{0}“ würde alles ausschließen." } },
            { "opzione.vietata", new[] {
                "Opzione di Robocopy non consentita: {0}", "Robocopy option not allowed: {0}", "Opción de Robocopy no permitida: {0}", "Option de Robocopy non autorisée : {0}", "Nicht erlaubte Robocopy-Option: {0}" } },

            // ---------- Esito di Robocopy ----------
            { "rc.analisi", new[] {
                "Robocopy non è riuscito ad analizzare le cartelle.\n{0}", "Robocopy could not scan the folders.\n{0}", "Robocopy no ha podido analizar las carpetas.\n{0}",
                "Robocopy n'a pas pu analyser les dossiers.\n{0}", "Robocopy konnte die Ordner nicht untersuchen.\n{0}" } },
            { "rc.interrotto", new[] {
                "Interrotto, forse incompleto in destinazione", "Interrupted, possibly incomplete in the destination", "Interrumpido, quizá incompleto en el destino",
                "Interrompu, peut-être incomplet dans la destination", "Unterbrochen, im Ziel möglicherweise unvollständig" } },
            { "rc.parallelo", new[] {
                "Gli ultimi file in corso possono essere incompleti in destinazione: ripeti la copia per completarli.",
                "The last files in progress may be incomplete in the destination: run the copy again to complete them.",
                "Los últimos archivos en curso pueden estar incompletos en el destino: repite la copia para completarlos.",
                "Les derniers fichiers en cours peuvent être incomplets dans la destination : relancez la copie pour les compléter.",
                "Die zuletzt bearbeiteten Dateien können im Ziel unvollständig sein: Wiederholen Sie den Vorgang, um sie zu vervollständigen." } },
            { "rc.non.copiati", new[] {
                "Robocopy segnala {0} elemento non copiato: controlla anche il registro.|Robocopy segnala {0} elementi non copiati: controlla anche il registro.",
                "Robocopy reports {0} item not copied: check the log as well.|Robocopy reports {0} items not copied: check the log as well.",
                "Robocopy indica {0} elemento sin copiar: consulta también el registro.|Robocopy indica {0} elementos sin copiar: consulta también el registro.",
                "Robocopy signale {0} élément non copié : consultez aussi le journal.|Robocopy signale {0} éléments non copiés : consultez aussi le journal.",
                "Robocopy meldet {0} nicht kopiertes Element: Prüfen Sie auch das Protokoll.|Robocopy meldet {0} nicht kopierte Elemente: Prüfen Sie auch das Protokoll." } },
            { "rc.conflitto", new[] {
                "Alcuni elementi non sono stati copiati perché in destinazione c'è un file dove servirebbe una cartella, o viceversa. Controlla il registro.",
                "Some items were not copied because the destination has a file where a folder is needed, or vice versa. Check the log.",
                "Algunos elementos no se han copiado porque en el destino hay un archivo donde haría falta una carpeta, o al revés. Consulta el registro.",
                "Certains éléments n'ont pas été copiés car la destination contient un fichier là où il faudrait un dossier, ou l'inverse. Consultez le journal.",
                "Einige Elemente wurden nicht kopiert, weil im Ziel eine Datei liegt, wo ein Ordner nötig wäre, oder umgekehrt. Prüfen Sie das Protokoll." } },
            { "rc.uscita", new[] { "Codice di uscita {0}", "Exit code {0}", "Código de salida {0}", "Code de sortie {0}", "Beendigungscode {0}" } },

            // ---------- Errori di Windows più comuni ----------
            { "err", new[] { "{0} (errore {1})", "{0} (error {1})", "{0} (error {1})", "{0} (erreur {1})", "{0} (Fehler {1})" } },
            { "err.2", new[] { "File non trovato", "File not found", "Archivo no encontrado", "Fichier introuvable", "Datei nicht gefunden" } },
            { "err.3", new[] { "Percorso non trovato", "Path not found", "Ruta no encontrada", "Chemin introuvable", "Pfad nicht gefunden" } },
            { "err.5", new[] { "Accesso negato", "Access denied", "Acceso denegado", "Accès refusé", "Zugriff verweigert" } },
            { "err.19", new[] { "Disco protetto da scrittura", "Drive is write-protected", "Disco protegido contra escritura", "Disque protégé en écriture", "Datenträger ist schreibgeschützt" } },
            { "err.21", new[] { "Disco non pronto", "Drive not ready", "El disco no está listo", "Disque non prêt", "Laufwerk nicht bereit" } },
            { "err.32", new[] {
                "File in uso da un altro programma", "File in use by another program", "Archivo en uso por otro programa", "Fichier utilisé par un autre programme", "Datei wird von einem anderen Programm verwendet" } },
            { "err.33", new[] {
                "File bloccato da un altro programma", "File locked by another program", "Archivo bloqueado por otro programa", "Fichier verrouillé par un autre programme", "Datei ist durch ein anderes Programm gesperrt" } },
            { "err.53", new[] { "Percorso di rete non trovato", "Network path not found", "Ruta de red no encontrada", "Chemin réseau introuvable", "Netzwerkpfad nicht gefunden" } },
            { "err.59", new[] { "Errore di rete", "Network error", "Error de red", "Erreur réseau", "Netzwerkfehler" } },
            { "err.64", new[] { "Connessione di rete interrotta", "Network connection lost", "Conexión de red interrumpida", "Connexion réseau interrompue", "Netzwerkverbindung unterbrochen" } },
            { "err.67", new[] { "Nome di rete non trovato", "Network name not found", "Nombre de red no encontrado", "Nom de réseau introuvable", "Netzwerkname nicht gefunden" } },
            { "err.112", new[] {
                "Spazio insufficiente sulla destinazione", "Not enough space in the destination", "No hay espacio suficiente en el destino", "Espace insuffisant dans la destination", "Nicht genügend Speicherplatz im Ziel" } },
            { "err.121", new[] { "La rete non risponde", "The network is not responding", "La red no responde", "Le réseau ne répond pas", "Das Netzwerk antwortet nicht" } },
            { "err.123", new[] {
                "Nome di file non valido per la destinazione", "File name not valid for the destination", "Nombre de archivo no válido para el destino", "Nom de fichier non valide pour la destination", "Dateiname für das Ziel ungültig" } },
            { "err.206", new[] { "Nome o percorso troppo lungo", "Name or path too long", "Nombre o ruta demasiado largos", "Nom ou chemin trop long", "Name oder Pfad zu lang" } },
            { "err.223", new[] {
                "File troppo grande per il disco di destinazione", "File too large for the destination drive", "Archivo demasiado grande para el disco de destino", "Fichier trop volumineux pour le disque de destination", "Datei zu groß für das Ziellaufwerk" } },
            { "err.1326", new[] {
                "Nome utente o password non corretti", "Wrong user name or password", "Usuario o contraseña incorrectos", "Nom d'utilisateur ou mot de passe incorrect", "Benutzername oder Kennwort falsch" } },
        };
    }
}
