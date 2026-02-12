using System;

namespace KavovarStatePattern
{
    public interface ICoffeeMachineState
    {
        void HandleButton(CoffeeMachine machine);
        string GetStatusName();
    }

    public class CoffeeMachine
    {
        private ICoffeeMachineState _currentState;

        public CoffeeMachine()
        {
            _currentState = new WaitingState();
        }

        public void SetState(ICoffeeMachineState newState)
        {
            Console.WriteLine($"--- Přechod do stavu: {newState.GetStatusName()} ---");
            _currentState = newState;
        }

        public void PressButton()
        {
            Console.WriteLine($"[Stisknuto tlačítko ve stavu: {_currentState.GetStatusName()}]");
            _currentState.HandleButton(this);
        }
    }
    public class WaitingState : ICoffeeMachineState
    {
        public void HandleButton(CoffeeMachine machine)
        {
            Console.WriteLine("Kávovar: Otevírám nabídku nápojů. Vyberte si kávu...");
            machine.SetState(new GrindingState());
        }

        public string GetStatusName() => "Čekání";
    }
    public class GrindingState : ICoffeeMachineState
    {
        public void HandleButton(CoffeeMachine machine)
        {
            Console.WriteLine("Kávovar: RUŠÍM PROCES! Vysypávám namletou kávu do odpadu.");
            machine.SetState(new WaitingState());
        }

        public string GetStatusName() => "Mletí kávy";
    }

    public class PouringState : ICoffeeMachineState
    {
        public void HandleButton(CoffeeMachine machine)
        {
            Console.WriteLine("VAROVÁNÍ: Tlačítko je neaktivní! Probíhá výdej horké vody.");
        }

        public string GetStatusName() => "Nalévání vody";
    }

    class Program
    {
        static void Main(string[] args)
        {
            CoffeeMachine machine = new CoffeeMachine();

            machine.PressButton(); 

            Console.WriteLine();

            machine.PressButton();

            Console.WriteLine();

            machine.SetState(new PouringState());
            machine.PressButton();

            Console.WriteLine("\nDemo ukončeno. Stiskněte libovolnou klávesu...");
            Console.ReadKey();
        }
    }
}