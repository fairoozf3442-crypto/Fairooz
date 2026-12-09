using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class ColorSwapper : MonoBehaviour
{
    public List<GameObject> targets;
    public List<SpriteRenderer> targetSprite;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // a for loop uses a placeholder int to count through lists or arrays
        // the placeholder int can be used to check each valod index position
        for(int i = 0; i < targets.Count; i = i +1)
        {
            Debug.Log("target at index " + i + " is name: " + targets[i].name);
            targetSprite.Add(targets[i].GetComponent<SpriteRenderer>());
        }
    }

    // Update is called once per frame
    void Update()
    {
        if(Keyboard.current.spaceKey.isPressed)
        {
            // foreach loops ennumerat or count through every valid entry in a list
            foreach(SpriteRenderer sr in targetSprite)
            {
                sr.color = Color.red;
            }
        }
    }
}
