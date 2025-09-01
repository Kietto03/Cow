using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Rendering;

public class CatchCows : MonoBehaviour
{
    private GameObject cowCatch;
    private float distance;
    public float countdown = 30;
    public float speed = 5;
    private bool CheckCow = false;
    public GameObject UIquestion;
    public int posZ;
    private void OnEnable()
    {
        QuestionUI.AnswerSelected += HandleAnswer;
    }

    private void OnDisable()
    {
        QuestionUI.AnswerSelected -= HandleAnswer;
    }

    private void HandleAnswer(bool isCorrect)
    {
        if (isCorrect)
        {
            Debug.Log("Người chơi chọn đúng!");
            // Thực hiện logic cho đáp án đúng
            gameObject.transform.GetChild(0).SetParent(null,true);
            cowCatch.GetComponent<Cow>().enabled = true;
            cowCatch = null;
            
            UIquestion.SetActive(false);
        }
        else
        {
            Debug.Log("Người chơi chọn sai!");

            foreach (Transform child in transform)
            {
                Destroy(child.gameObject);
            }
            cowCatch = null;
            CheckCow = false;
            UIquestion.SetActive(false);
            
            // Thực hiện logic cho đáp án sai
        }
    }
   /* IEnumerable WaitDestroyObject(GameObject cow)
    {
        yield return new WaitForSeconds(2f);
        Destroy(cow);
        cowCatch = null;
        CheckCow = false;
    }*/
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(cowCatch == null)
        {
            transform.position = Vector3.MoveTowards(transform.position, new Vector3(0,9, posZ), speed * Time.deltaTime);
            countdown = countdown - Time.deltaTime;
            speed = 5;
        }
        if (countdown <= 0 && cowCatch == null)
        {
            
            FindCowCatch();
            countdown = 120;
        }
        if(cowCatch == null)
        {
            return;
        }
       
        distance = Vector3.Distance(gameObject.transform.position, cowCatch.gameObject.transform.position);
        if (distance <= 0.2 && !CheckCow)
        {
            UIquestion.SetActive(true);
            CheckCow = true;
            cowCatch.gameObject.transform.SetParent(gameObject.transform, true);
            speed = 0;        
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, cowCatch.gameObject.transform.position, speed * Time.deltaTime);
        }
    }

    private void FindCowCatch()
    {
        Cow[] cows = FindObjectsOfType<Cow>();
        List<Cow> sameTierCows = new List<Cow>();
        int currentTier = GetHighestTier(cows);
        foreach (var cow in cows)
        {
            if (cow.tier == currentTier)
            {
                sameTierCows.Add(cow);
                break;
            }
        }
        cowCatch = sameTierCows[0].gameObject;
        cowCatch.GetComponent<Cow>().enabled = false;
        if (cowCatch.GetComponent<Cow>().tier >= 6 && cowCatch.GetComponent<Cow>().tier <= 12)
        {
            gameObject.GetComponent<SortingGroup>().sortingOrder = 1;
        }
        else if (cowCatch.GetComponent<Cow>().tier > 12)
        {
            gameObject.GetComponent<SortingGroup>().sortingOrder = 2;
        }
        else
        {
            gameObject.GetComponent<SortingGroup>().sortingOrder = 0;
        }
        posZ = ((int)cowCatch.transform.position.z);
        transform.position = new Vector3(0, 9, posZ);
    }

    private int GetHighestTier(Cow[] cows)
    {
        int highestTier = -1;
        foreach (var cow in cows)
        {
            if (cow.tier > highestTier)
            {
                highestTier = cow.tier;
            }
        }
        return highestTier;
    }
}
