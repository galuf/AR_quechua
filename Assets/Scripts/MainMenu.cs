using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;


public class MainMenu : MonoBehaviour
{

    public string usuarioGlobal;
    // Start is called before the first frame update
    void Start()
    {
        usuarioGlobal = global.usuario;
        Debug.Log("UsuarioGlobal: " + usuarioGlobal + " FIN peticion");
    }

    // Update is called once per frame
    void Update()
    {

    }
    public void EscenaProyecto(){

        SceneManager.LoadScene("Aprender");
        //Debug.Log("HOla a todos desde EscenaProyecto");

    }
    public void EscenaExaminar_Main()
    {
        SceneManager.LoadScene("Examinar_Main");
    }

}
