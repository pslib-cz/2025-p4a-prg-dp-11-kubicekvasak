using System;
using System.Collections.Generic;

namespace CoffeeMachineDesignPattern
{
    // Interface pro stav kávovaru
    public interface ICoffeeMachineState
    {
        string Name { get; }
        void HandleMainButton(CoffeeMachine machine);
    }

    // Kontextový objekt - Kávovar
    public class CoffeeMachine
    {
        private readonly List<string> _activityLog = new List<string>();
        private ICoffeeMachineState _currentState;

        public CoffeeMachine()
        {
            _currentState = WaitingState.Instance;
            Record($"Stav kávovaru: {_currentState.Name}");
        }

        public string CurrentStateName => _currentState.Name;
        public IReadOnlyList<string> ActivityLog => _activityLog;

        // Vstup od uživatele
        public void PressMainButton()
        {
            Record($"Stisk hlavního tlačítka ve stavu {_currentState.Name}");
            _currentState.HandleMainButton(this);
        }

        // Změny stavu z vnějšku (v reálu ze senzorů / časovačů)
        public void StartGrinding()
        {
            Record("Začínám mlít kávu.");
            TransitionTo(GrindingState.Instance);
        }

        public void StartPouringHotWater()
        {
            Record("Začínám nalévat horkou vodu.");
            TransitionTo(PouringState.Instance);
        }

        public void FinishDispensing()
        {
            Record("Příprava nápoje byla dokončena.");
            TransitionTo(WaitingState.Instance);
        }

        // Různé akce kávovaru volané ze samotných stavů (zapouzdřené efekty)
        internal void OpenDrinkMenu()
        {
            Record("Otevírám nabídku nápojů.");
        }

        internal void CancelGrinding()
        {
            Record("Ruším mletí a vracím kávovar do klidového stavu.");
            TransitionTo(WaitingState.Instance);
        }

        internal void IgnoreButtonForSafety()
        {
            Record("Tlačítko je z bezpečnostních důvodů neaktivní.");
        }

        // Vnitřní přepnutí stavu
        private void TransitionTo(ICoffeeMachineState newState)
        {
            _currentState = newState;
            Record($"Stav kávovaru: {_currentState.Name}");
        }

        private void Record(string message)
        {
            _activityLog.Add(message);
        }
    }

    // Konkrétní stav: Čekání
    public sealed class WaitingState : ICoffeeMachineState
    {
        public static WaitingState Instance { get; } = new WaitingState();
        private WaitingState() { }

        public string Name => "Čekání";

        public void HandleMainButton(CoffeeMachine machine)
        {
            machine.OpenDrinkMenu();
        }
    }

    // Konkrétní stav: Mletí
    public sealed class GrindingState : ICoffeeMachineState
    {
        public static GrindingState Instance { get; } = new GrindingState();
        private GrindingState() { }

        public string Name => "Mletí kávy";

        public void HandleMainButton(CoffeeMachine machine)
        {
            machine.CancelGrinding();
        }
    }

    // Konkrétní stav: Nalévání vody
    public sealed class PouringState : ICoffeeMachineState
    {
        public static PouringState Instance { get; } = new PouringState();
        private PouringState() { }

        public string Name => "Nalévání vody";

        public void HandleMainButton(CoffeeMachine machine)
        {
            machine.IgnoreButtonForSafety();
        }
    }

    // Ukázka použití v programu
    class Program
    {
        static void Main(string[] args)
        {
            var machine = new CoffeeMachine();

            machine.PressMainButton();

            machine.StartGrinding();
            machine.PressMainButton();

            machine.StartPouringHotWater();
            machine.PressMainButton();

            machine.FinishDispensing();

            Console.WriteLine("--- LOG KÁVOVARU ---");
            foreach (var entry in machine.ActivityLog)
            {
                Console.WriteLine(entry);
            }
        }
    }
}
