using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroupController : MonoBehaviour
{
    public List<Person> groupMembers = new List<Person>();
    private bool isGroupStopped = false;
    public float cohesionStrength = 2f; 
    private BoxCollider groupCollider;
    public static int numGroup = 0;
    private bool passDoor = false;

    void Start()
    {
        numGroup++;
        groupCollider = gameObject.AddComponent<BoxCollider>();
        groupCollider.isTrigger = true;
    }

    void Update()
    {
        UpdateCollider();
        if (!passDoor && transform.position.x < -1)
        {
            passDoor = true;
        }
        if (transform.position.x < -25)
        {
            foreach (var member in groupMembers)
            {
                member.canDestroy = true;
            }
            numGroup--;
            Destroy(gameObject);
        }
    }

    public void AddMember(Person person)
    {
        if (!groupMembers.Contains(person))
        {
            groupMembers.Add(person);
            person.groupController = this;
        }
    }

    public void StopGroup()
    {
        isGroupStopped = true;
        foreach (var member in groupMembers)
        {
            member.isMoving = false;
        }
    }
    public void MoveGroup()
    {
        isGroupStopped = false;
        foreach (var member in groupMembers)
        {
            member.isMoving = true;
        }
    }

    public bool IsGroupStopped()
    {
        return isGroupStopped;
    }

    private void FixedUpdate()
    {
        Vector3 lookDirection = -transform.right;
        if (Physics.Raycast(transform.position + new Vector3(-this.GetComponent<BoxCollider>().size.x/2, 2, 0), lookDirection, out RaycastHit hit, 2.5f))
        {
            StopGroup();
        }
        else
        {
            MoveGroup();
        }
    }
    private void UpdateCollider()
    {
        if (groupMembers.Count == 0) return;

        Bounds bounds = new Bounds(groupMembers[0].transform.position, Vector3.zero);
        foreach (var member in groupMembers)
        {
            bounds.Encapsulate(member.transform.position);
        }
        transform.position = bounds.center;
        groupCollider.center = bounds.center - transform.position;
        groupCollider.size = bounds.size + new Vector3(0,5,0);
    }
}