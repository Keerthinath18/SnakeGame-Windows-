using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Linq;

public class OperationComplexityGameOver : MonoBehaviour
{
    public TextMeshProUGUI complexityAddSubText;
    public TextMeshProUGUI complexityMulDivText;

    public Toggle _additionToggle;
    public Toggle _subtractionToggle;
    public Toggle _multiplicationToggle;
    public Toggle _divisionToggle;

    public Color activeColor;

    private void SetAddSubComplexityText()
    {
        string plus = _additionToggle.isOn ? "+" : "";
        string minus = _subtractionToggle.isOn ? "-" : "";
        
        string operations = string.Join(" ", new[] { plus, minus }.Where(op => !string.IsNullOrEmpty(op)));
        
        if (string.IsNullOrEmpty(operations))
        {
            complexityAddSubText.text = ""; 
        }
        else
        {
            complexityAddSubText.text = $"{operations} {PlayerPrefs.GetInt("SliderAddSub", 1)}";
        }
    }

    private void SetMulDivComplexityText()
    {
        int complexityValue = PlayerPrefs.GetInt("SliderMulDiv", 1);
        string multiplication = _multiplicationToggle.isOn ? "<sprite name=\"MultiplicationSign\">" : "";
        string division = _divisionToggle.isOn ? "<sprite name=\"DivisionSign\">" : "";
        
        string operations = string.Join(" ", new[] { multiplication, division }.Where(op => !string.IsNullOrEmpty(op)));
        
        if (string.IsNullOrEmpty(operations))
        {
            complexityMulDivText.text = "";
        }
        else
        {
            complexityMulDivText.text = $"{operations} {complexityValue}";
        }
    }

    public void SetTexts()
    {
        SetAddSubComplexityText();
        SetMulDivComplexityText();
    }
}


