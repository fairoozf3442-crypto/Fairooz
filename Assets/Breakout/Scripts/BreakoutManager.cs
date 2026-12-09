using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BreakoutManager : MonoBehaviour
{
    
    //I use a static variable to make this accessible from anywhere
    //You can access this variable from anywhere by typing 'BreakoutManager.Me'
    //No need to capture the BreakoutManager in a variable name first, like you usually need
    public static BreakoutManager Me;
    //As a manager, I keep a link to all the major game elements
    public PaddleController Paddle;
    public BallController Ball;
    
    //The brick prefab
    public BrickController BrickPrefab;
    
    //I keep a list of all bricks that exist
    public List<BrickController> AllBricks;
    public Vector2 brickArrayBounds = Vector2.one; 
    public Vector2 brickArrayPadding = Vector2.zero;
    public Transform leftWall, rightWal, topWall;
    
    void Start()
    {
        //I need to register myself as 'the' BreakoutManager
        Me = this;
        float xLength = Mathf.Abs(leftWall.position.x - rightWal.position.x);
        xLength -= leftWall.localScale.x;
        //fine this xScale of the brickPrefab
        float xScale = BrickPrefab.transform.localScale.x;
        float yScale = BrickPrefab.transform.localScale.y;
        //this line of code does a couple things 
        //first we're using a rounding function (Mathf.Floor) to find the nearest int that is LESS THAN (xLength/xScale)
        //finally we're casting to an int using the (int) shorthand 
        int xCount = (int)Mathf.Floor(xLength / xScale);
        Debug.Log("xLength: " + xLength + "possible xCount: " + xCount);
        //we can use a for loop to spam all of our brick at once more efficiently
        for(int i = 0; i < brickArrayBounds.x; i++)
        {
            for(int j = 0; j < brickArrayBounds.y; j++)
            {
                //inside the loop we simply instantiate for each new index i value
                //for now we're just generating a random position for each one 
                float xPos = (i * xScale) + (i * brickArrayPadding.x);
                float yPos = (j * yScale) + (j * brickArrayPadding.y);
                BrickController b = Instantiate(BrickPrefab,new Vector3(xPos, 1, 0),Quaternion.identity);
                //since we are storing the instantiate in our new "b" varlable, we can print debuges to validate what 
                Debug.Log("spaened new brick, position is: " + b.transform.position + ". array: " + i + ", " + j); 
            }
        }

        //This is the code for spawning bricks. It's not very good.
        //How could we make this spawn lots of bricks more efficiently?
        for(int i =0; i < brickArrayBounds.x; i++)
        {
            for(int j = 0; j < brickArrayBounds.y; j++)
            {
                Debug.Log("new brick at: " + i + " " + j);
            }
            //inside the loop we simply instiate for each new index i value
            //for now we're just generaing a random positon for each one
            float xPos = (i * xScale) + (i * brickArrayPadding.x);
            BrickController b = Instantiate(BrickPrefab,new Vector3(Random.Range(-5,5), Random.Range(-5, 5),0), Quaternion.identity);
            // since we are storing the instantiat in our new "b" variable, we can print debuge
            Debug.Log("spawned new brick at: " + b.transform.position);
        }
    
    }

    void Update()
    {
        //Check to see if all the bricks have been broken
        if (AllBricks.Count == 0)
        {
            //If so, win
            SceneManager.LoadScene("You Win");
        }
    }


}
