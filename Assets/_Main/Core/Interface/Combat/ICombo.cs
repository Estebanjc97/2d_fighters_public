using UnityEngine;
using UnityEngine.Events;

namespace QueChimbaGames.PoliticalFighter.Interfaces
{
    public interface ICombo 
    {
        public UnityEvent OnComboWindowOpen { get; }
        public UnityEvent OnComboWindowClosed { get; }

        public void OpenComboWindow();
    }
}
