using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Berry : MonoBehaviour
{
    public bool isDragged;
    public float timer = 10f;
    public Color color;
    Vector3 offSet;
    GameObject cow;

    private IBerry berry;
    private void OnMouseUp()
    {
        isDragged = false;
    }

    private void OnMouseDrag()
    {
        isDragged = true;
        transform.position = Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 10)) + offSet;
    }

    private void OnMouseDown()
    {
        offSet = transform.position - Camera.main.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 10));
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (isDragged)
        {
            if (collision.CompareTag("Cow"))
            {
                cow = collision.gameObject;
                if (IsCowInMap1(cow))
                {
                    gameObject.GetComponent<SpriteRenderer>().enabled = false;
                    gameObject.GetComponent<BoxCollider2D>().enabled = false;
                    SetBerry();
                    StartCoroutine(ExecuteCommandCoroutine());
                }
                else
                {
                    Debug.Log("Cow is not in map 1");
                }
            }
        }
    }

    private void SetBerry()
    {
        switch (GameManager.Instance.index)
        {
            case 0:
                berry = new BerryIndex0(color, timer);
                break;
            case 1:
                berry = new BerryIndex1(color, timer);
                break;
            case 2:
                berry = new BerryIndex2(color, timer);
                break;
            case 3:
                berry = new BerryIndex3(color, timer);
                break;
            default:
                throw new System.ArgumentOutOfRangeException();
        }
    }

    private IEnumerator ExecuteCommandCoroutine()
    {
        if (berry != null)
        {
            yield return StartCoroutine(berry.ExecuteCoroutine(cow.GetComponent<Cow>()));
            Destroy(gameObject);
        }
    }
    private bool IsCowInMap1(GameObject cow)
    {

        return cow.transform.position.z == 0;

    }
}
