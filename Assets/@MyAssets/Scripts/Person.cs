using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Person : MonoBehaviour
{
    public bool isMoving;
    public GameObject door;
    private float speed = 2.5f;
    public Animator animator;
    public GroupController groupController;
    private bool isFalling;
    private bool waitdoor;
    public bool canDestroy = false;
    private void Start()
    {
        animator = GetComponent<Animator>();
    }

    public void setSpeed(float speed)
    {
        this.speed = speed;
    }

    void Update()
    {
        if (transform.position.x < -25 && canDestroy)
        {
            Destroy(gameObject);
        }
        if (groupController != null && groupController.IsGroupStopped())
        {
            isMoving = false;
        }
        else
        {

            if (waitdoor)
            {
                isMoving = false;
            }

        }

        if (isMoving && !isFalling)
        {
            transform.position += speed * Vector3.left * Time.deltaTime;
        }
        animator.SetBool("IsWalking", isMoving);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("doorRight"))
        {
            animator.SetTrigger("hitRight");
            StartCoroutine(MoveBack());
        }
        if (collision.gameObject.CompareTag("doorLeft"))
        {
            animator.SetTrigger("hitLeft");
            StartCoroutine(MoveBack());
        }
        if (collision.gameObject.CompareTag("door"))
        {
            waitdoor = true;
        }
    }
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("door"))
        {
            waitdoor = false;
        }
    }
    IEnumerator MoveBack()
    {
        isFalling = true;
        Vector3 posicionInicial = gameObject.transform.position;
        Vector3 posicionFinal = posicionInicial + gameObject.transform.forward * 2f;

        float tiempo = 0;
        while (tiempo < 0.8f)
        {
            gameObject.transform.position = Vector3.Lerp(posicionInicial, posicionFinal, tiempo / 0.2f);
            tiempo += Time.deltaTime;
            yield return null;
        }
        yield return new WaitForSeconds(1f);
        isFalling = false;
    }
}