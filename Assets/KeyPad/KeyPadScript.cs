using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class KeyPadScript : MonoBehaviour, IVRClickable
{
    public int[] Code;
    public string CodeLength = "4";
    private int Presses;
    private string result;
    
    private string ScreenText;
    public GameObject Screen;
    public string Correct;
    private int reset;
    private TextMeshPro screenTMP;


    void Start()
    {
      
        Code = new int[(Convert.ToInt32(CodeLength))];
        Presses = 0;

        if (Screen != null)
        {
            screenTMP = Screen.GetComponent<TextMeshPro>();
        }
    }

    void Update()
    {
        if (screenTMP != null)
        {
            ScreenText = string.Join("", Code.Select(i => i.ToString()).ToArray());
            screenTMP.text = ScreenText;
        }
    }

    public void OnVRClick(GameObject hitObject)
    {
        if (hitObject.name == "Base") return;

        Number numberComp = hitObject.GetComponent<Number>();
        if (numberComp == null) return;

        int codeLen = Convert.ToInt32(CodeLength);

        if (Presses < codeLen)
        {
            Debug.Log(hitObject.name);
            Code[Presses] = numberComp.number;
            Presses += 1;
        }

        if (Presses == codeLen)
        {
            result = string.Join("", new List<int>(Code).ConvertAll(i => i.ToString()).ToArray());
            Debug.Log(result);

            if (Correct == result)
            {
                // Add your door-unlock logic here
                Debug.Log("The Code Entered Is Correct");
            }
            else
            {
                Presses = 0;
                reset = codeLen - 1;
                do
                {
                    Code[reset] = 0;
                    reset -= 1;
                } while (reset > -1);
            }
        }
    }
}






        // ScreenText = string.Join("", Code.Select(i => i.ToString()).ToArray());
        // Screen.GetComponent<TMPro.TextMeshPro>().text = ScreenText;

        // if (Input.GetMouseButtonDown(0))
        // {

        //     Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        //     RaycastHit hit;
        //     if (Physics.Raycast(ray, out hit, 10))
        //     {
                
        //        if(Presses < Convert.ToInt32(CodeLength))
        //         {
        //             if (hit.transform.gameObject.name == "Base") { }
        //             else
        //             {
        //                 Debug.Log(hit.transform.gameObject.name);
        //                 Code[Presses] = hit.transform.gameObject.GetComponent<Number>().number;
        //                 Presses += 1;
        //             }
        //         }
        //        if (Presses == Convert.ToInt32(CodeLength))
        //         {
        //            result = String.Join("", new List<int>(Code).ConvertAll(i => i.ToString()).ToArray());
        //             Debug.Log(result);
        //             if(Correct == result)
        //             {
        //                 // This is where you can add you're own code that will run when the correct code has been entered
        //                 Debug.Log("The Code Entered Is Correct");
        //             }
        //             else
        //             {
        //                 Presses = 0;
        //                 reset = Convert.ToInt32(CodeLength)-1;
        //                 do
        //                 {
        //                     Code[reset] = 0;
        //                     reset -= 1;
        //                 } while (reset > -1);

        //             }
        //         }
        //     }

        // }

