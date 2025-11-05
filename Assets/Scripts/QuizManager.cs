using System.Net;
using System.Text;
using System.IO;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;


public class QuizManager : MonoBehaviour
{

    public List<QuestionAndAnswers> QnA;
    public GameObject[] options;
    public int currentQuestion;
    public Text QuestionTxt;
    public Text ScoreTxt;
    public GameObject QuizPanel;
    public GameObject GOPanel;

    public string usuarioGlobal;

    int TotalQuestions = 0;
    public int score;

    private void Start()
    {
        TotalQuestions = QnA.Count;
        GOPanel.SetActive(false);
        generateQuestion();

    }
    public void Regresar()
    {
        SceneManager.LoadScene("Examinar_Main");
    }

    void GameOver()
    {
        usuarioGlobal = global.usuario;
        QuizPanel.SetActive(false);
        GOPanel.SetActive(true);
        ScoreTxt.text = score + "/" + TotalQuestions;
        
         //Fetch api nodejs
         var url = $"https://infallible-liskov.169-197-183-10.plesk.page/api/notas/create";
         var request = (HttpWebRequest)WebRequest.Create(url);
         string json = $"{{\"name\":\"{usuarioGlobal}\", \"point\":\"{score}\"}}";
         request.Method = "POST";
         request.ContentType = "application/json";
         request.Accept = "application/json";
         using (var streamWriter = new StreamWriter(request.GetRequestStream()))
         {
             streamWriter.Write(json);
             streamWriter.Flush();
             streamWriter.Close();
         }
         try
         {
             using (WebResponse response = request.GetResponse())
             {
                 using (Stream strReader = response.GetResponseStream())
                 {
                     if (strReader == null) return;
                     using (StreamReader objReader = new StreamReader(strReader))
                     {
                         string responseBody = objReader.ReadToEnd();
                         // Do something with responseBody
                         Debug.Log(responseBody);
                     }
                 }
             }
         }
         catch (WebException ex)
         {
             // Handle error
             Debug.Log("Error nada de esto servio");
         }      
            
        Debug.Log("El usuario: " + usuarioGlobal +" Obtuvo: " + score + " puntos");
    }

    public void correct()
    {
        score += 1;
        QnA.RemoveAt(currentQuestion);
        generateQuestion();

    }
    public void wrong()
    {
        QnA.RemoveAt(currentQuestion);
        generateQuestion();

    }
    void SetAnswers()
    {
        for (int i = 0; i < options.Length; i++) {
            options[i].GetComponent<AnswerScript>().isCorrect = false;
            options[i].transform.GetChild(0).GetComponent<Text>().text = QnA[currentQuestion].Answers[i];

            if (QnA[currentQuestion].CorrectAnswer == i + 1)
            {
                options[i].GetComponent<AnswerScript>().isCorrect = true;
            }
        }    
        
    }

    void generateQuestion()
    {
        if (QnA.Count > 0)
        {
            currentQuestion = Random.Range(0, QnA.Count);
            QuestionTxt.text = QnA[currentQuestion].Question;
            SetAnswers();
        }
        else
        {
            Debug.Log("Out of questions");
            GameOver();

        }
        

        
    }


}


