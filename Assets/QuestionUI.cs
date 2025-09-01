using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;

[System.Serializable]
public struct Question
{
    public string question;
    public string answer1Txt;
    public string answer2Txt;
    public bool answer1;
    public bool answer2;
}
public class QuestionUI : MonoBehaviour
{
    public TextMeshProUGUI questionText;
    public TextMeshProUGUI answerText1;
    public TextMeshProUGUI answerText2;
    public List<Question> listQuestion = new();
    public int questionCurrent;
    public delegate void OnAnswerSelected(bool isCorrect);
    public static event OnAnswerSelected AnswerSelected;

    // Hàm xử lý khi chọn Đúng
    public void Button1()
    {    
        AnswerSelected?.Invoke(listQuestion[questionCurrent].answer1); // Gửi giá trị đúng
    }

    // Hàm xử lý khi chọn Sai
    public void Button2()
    {
        AnswerSelected?.Invoke(listQuestion[questionCurrent].answer2); // Gửi giá trị sai
    }
    private void OnEnable()
    {
        questionCurrent = Random.Range(0, listQuestion.Count);
        questionText.text = listQuestion[questionCurrent].question;
        answerText1.text = listQuestion[questionCurrent].answer1Txt;
        answerText2.text = listQuestion[questionCurrent].answer2Txt;
    }
    // Start is called before the first frame update
 
   
}
