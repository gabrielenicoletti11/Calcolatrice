# Calcolatrice Console App (C#)

Una calcolatrice interattiva per riga di comando sviluppata in C#. Il programma si distingue per una struttura del codice modulare basata su funzioni e procedure, e include controlli automatici per le eccezioni matematiche (come le divisioni per zero) e la gestione degli esponenti negativi.

---

## Funzionalita Principali

L'applicazione offre un menu grafico colorato e permette di eseguire 5 operazioni matematiche:

* **Somma** e **Sottrazione** (con supporto ai numeri decimali).
* **Moltiplicazione** (con supporto ai numeri decimali).
* **Divisione Gestita**: 
  * Identifica i casi di divisione impossibile (numero diviso 0).
  * Identifica i casi di divisione indeterminata (0 diviso 0).
* **Potenza Avanzata**: 
  * Gestisce correttamente sia esponenti positivi che esponenti negativi (calcolo tramite il reciproco della base).

---

## Flusso di Utilizzo

1. **Pianificazione**: All'avvio il programma richiede all'utente il numero di operazioni totali da eseguire.
2. **Menu Interattivo**: Viene mostrata la tabella delle scelte e lo schermo si pulisce automaticamente ad ogni nuova operazione per mantenere l'interfaccia ordinata.
3. **Input e Output**: L'utente inserisce i dati richiesti e visualizza subito il risultato a schermo.
4. **Spegnimento**: Raggiunto il limite di operazioni impostato, la console mostra il messaggio di chiusura dell'applicazione.

---

## Architettura del Codice

Il software è stato scritto seguendo le pratiche di scomposizione in moduli:

### Input e Interfaccia
* `Tabella()`: Gestisce la veste grafica dei menu usando i colori della console.
* `primoOperando()` / `secondoOperando()`: Funzioni di lettura per l'aritmetica standard (tipo double).
* `Base()` / `Esponente()`: Funzioni di lettura specifiche per i numeri interi della potenza (tipo int).

### Core Matematico
* `Addizione()`, `Sottrazione()`, `Moltiplicazione()`, `Divisione()`: Funzioni che elaborano i dati e restituiscono il valore al blocco principale Main.
* `Potenza()`: Algoritmo personalizzato che sfrutta un ciclo for iterativo per calcolare l'elevamento a potenza senza l'uso di librerie esterne.

---

## Requisiti Tecnici

Per avviare ed eseguire il progetto localmente:
* **IDE**: Visual Studio 2022 o Visual Studio Code.
* **SDK**: .NET Core o .NET Framework (compatibile con C# 7.0 o versioni superiori).
