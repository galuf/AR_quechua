using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class Controller_login : MonoBehaviour
{
    public string input;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ReadStringInput(string s)
    {
        input = s;
        global.usuario = s;
        Debug.Log(input);
    }    
    
    public void EscenaMain()
    {
        SceneManager.LoadScene("MainMenu");
    }
}
