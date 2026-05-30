# Sistem de Gestiune a Licitațiilor (ProiectLicitații)

## Descriere Proiect
Acesta este un proiect academic dezvoltat pentru facultatea de **Cibernetică, Statistică și Informatică Economică (CSIE)**, specializarea **Informatică Economică**.
Aplicația reprezintă un sistem informatic de tip desktop (Windows Forms) care gestionează un proces de licitație, permițând administrarea ofertanților (candidaților), precum și a ofertelor depuse pentru diverse obiecte scoase la licitație.

## Funcționalități Implementate
- **Gestiunea Candidaților (CRUD cu Bază de Date):** Aplicația permite adăugarea, vizualizarea, modificarea și ștergerea candidaților (cu atribute precum CNP, Nume, Email, Telefon, Adresă). Datele sunt persistate folosind o bază de date locală **SQLite** (`licitatii.db`).
- **Gestiunea Ofertelor:** Utilizatorii pot înregistra oferte pentru licitațiile active, cu validarea prezenței candidaților.
- **Export / Import date (Fișiere Text):** Candidații pot fi exportați într-un fișier `.txt` pentru back-up și pot fi importați.
- **Drag & Drop:** Sistem ușor de utilizat prin care un fișier text cu lista de candidați poate fi tras (drag&drop) direct în tabelul (`ListView`) din interfață pentru import automat.
- **Rapoarte și Grafice:** Generarea de reprezentări grafice pentru evoluția ofertelor sau distribuția lor (`FormGrafic`).
- **Statistici Live:** Un element de tip User Control dedicat (`PanouStatistici`) pentru actualizarea în timp real a numărului de candidați și oferte procesate.
- **Facturare și Tipărire:** Determinarea câștigătorului prin găsirea ofertei cu valoarea maximă și desenarea/previzualizarea unei "Facturi Finale de Licitație" folosind GDI+ (`PrintDocument`).

## Tehnologii Utilizate
- **Limbaj / Platformă:** C# / .NET Framework 4.8
- **Interfață Grafică:** Windows Forms (WinForms)
- **Bază de Date:** SQLite (`System.Data.SQLite`)

## Structura Soluției
- `Form1.cs` - Interfața și logica principală a aplicației propuse.
- `FormAdaugaCandidat.cs` / `FormAdaugaOferta.cs` - Formulare pentru introducerea / modificarea datelor.
- `FormGrafic.cs` - Interfața secundară dedicată desenării graficului.
- `Candidat.cs`, `Oferta.cs`, `Licitatie.cs` - Clasele de domeniu ale aplicației (Entități).
- `PanouStatistici.cs` - User Control personalizat grafic pentru secțiunea de statistici.

## Instructiuni de Instalare / Verificare
1. Sistem de operare Windows cu minim .NET Framework 4.8.
2. Deschideți soluția `.sln` în Visual Studio.
3. Restaurați pachetele NuGet, esențiale pentru biblioteca SQLite (`System.Data.SQLite`).
4. Apăsați **Start** (F5). La prima rulare, fișierul bazei de date aferent se va genera automat în folderul executabilului.
