# Cvičení: Návrhový vzor State (Stav)

Tento projekt řeší zadání zaměřené na chování moderního kávovaru závislého na jeho aktuálním stavu. 

## Použitý návrhový vzor: **State (Stav)**

Použitím návrhového vzoru **State** se celá tato struktura zjednoduší. Vytvoří se jeden společný interface pro stav (State) a abstrahuje se chování tlačítka pro každou jednotlivou situaci do samostatných tříd (konkrétních stavů – `WaitingState`, `GrindingState`, `PouringWaterState`). Kávovar (Context) si pouze udržuje referenci na to, v jakém je zrovna vnitřním stavu.

Výhody tohoto řešení:
1. **Zbavení se rozsáhlých podmínek:** Metoda zapnutí tlačítka v kávovaru je naprosto triviální a pouze přepošle požadavek svému aktuálnímu vnitřnímu stavu.
2. **Dodržení Single Responsibility Principle (SRP):** Každá třída stavu má na starosti jen své specifické chování (např. co se stane při stisku tlačítka během mletí).
3. **Dodržení Open/Closed Principle (OCP):** Pokud v budoucnu přidáme další stav kávovaru (např. automatické "čištění" nebo "doplňování zrn"), vytvoříme úplně novou třídu stavu a nebudeme vůbec muset zasahovat a upravovat složitý if-else kód v hlavní třídě kávovaru.