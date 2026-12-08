using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class KeyPadScript : MonoBehaviour, IVRClickable
{
    [Header("Code Settings")]
    public int codeLength = 4;
    public string Correct = "1234";
    public float wrongCodeResetDelay = 0.75f;

    [Header("References")]
    public GameObject Screen;
    public GameObject targetToDestroy;

    private readonly List<int> enteredDigits = new List<int>();
    private TMP_Text screenTMP;
    private bool isLockedOut;
    private string statusOverride;

    void Start()
    {
        if (Screen != null)
        {
            screenTMP = Screen.GetComponentInChildren<TMP_Text>();
        }
        RefreshScreen();
    }

    public void OnVRClick(GameObject hitObject)
    {
        if (isLockedOut || hitObject == null || hitObject.name == "Base") return;

        Number numberComp = hitObject.GetComponentInParent<Number>();
        if (numberComp == null) return;

        int targetLen = Mathf.Max(1, codeLength);
        if (enteredDigits.Count >= targetLen) return;

        enteredDigits.Add(numberComp.number);
        statusOverride = null;
        RefreshScreen();

        if (enteredDigits.Count == targetLen)
        {
            string result = string.Join("", enteredDigits);
            Debug.Log($"Entered code: {result}");

            if (result == Correct)
            {
                Debug.Log("The Code Entered Is Correct");
                statusOverride = "OPEN";
                RefreshScreen();
                isLockedOut = true;

                if (targetToDestroy != null)
                {
                    Destroy(targetToDestroy);
                }
            }
            else
            {
                StartCoroutine(ResetAfterDelay());
            }
        }
    }

    private IEnumerator ResetAfterDelay()
    {
        isLockedOut = true;
        yield return new WaitForSeconds(wrongCodeResetDelay);

        enteredDigits.Clear();
        statusOverride = "TRY AGAIN";
        RefreshScreen();
        isLockedOut = false;
    }

    private void RefreshScreen()
    {
        if (screenTMP == null) return;

        if (!string.IsNullOrEmpty(statusOverride))
        {
            screenTMP.text = statusOverride;
            return;
        }

        screenTMP.text = string.Join("", enteredDigits);
    }
}