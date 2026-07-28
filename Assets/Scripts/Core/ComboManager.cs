using UnityEngine;

public class ComboManager : MonoBehaviour
{
    [SerializeField] private int maxMisses = 2;

    public int Combo => _combo;

    private int _combo;
    private int _remainingMisses;

    private void OnEnable()
    {
        ResetCombo();
    }

    public void RegisterTurn(int clearedLines)
    {
        Debug.Log($"Registering combo");
        if (clearedLines > 0)
        {
            _combo += clearedLines / 8;
            _remainingMisses = maxMisses;
            Debug.Log("COMBO X"+_combo);
            EventBus.Publish( new ComboEvent(_combo));
            return;
            
        }
        
        
        if (_combo == 0)
            return;

        _remainingMisses--;

        if (_remainingMisses <= 0)
            ResetCombo();
    }

    private void ResetCombo()
    {
        Debug.Log("COMBO RESET");
        _combo = 0;
        _remainingMisses = maxMisses;
    }
}