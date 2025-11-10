using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class CheckObjectDiscription : MonoBehaviour
{
    [SerializeField] TMP_Text text;
    [SerializeField] GameObject textPanel;
    Camera camera;

    private void Start()
    {
        camera = Camera.main;
        textPanel.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.F))
        {
            RaycastHit2D hit = Physics2D.Raycast(camera.ScreenToWorldPoint(Input.mousePosition), Vector2.zero);
            if (hit.collider != null)
            {
                GameObject target = hit.transform.gameObject;
                string description = GetObjectDescription(target.name);
                if (string.IsNullOrEmpty(description))
                {
                    textPanel.SetActive(false);
                }
                else
                {
                    text.text = description;
                    textPanel.SetActive(true);
                }
            }
            else
            {
                textPanel.SetActive(false);
            }
        }

    }
    public string GetObjectDescription(string name)
    {
        if (name.StartsWith("mana"))
        {
            return "restore MP";
        }
        else if (name.StartsWith("heal")) return "restore HP and add maxHP";
        else if (name.StartsWith("item0")) return "add max MP";
        else if (name.StartsWith("greatsword")) return "two-armed sword. Will take two arm slots to equip";
        else if (name.StartsWith("sword")) return "just a sword.";
        return null;
    }
}
