using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InstantiatePerson : MonoBehaviour
{
    public GameObject[] people;
    public Material[] skinMaterials;
    public Material[] clothesMaterials;
    public Material[] pantsMaterials;
    public Material[] hairMaterials;
    public Material[] backPackMaterial;
    public Collider ignoreCollider;

    public Toggle autoToggle;
    public Button manualButton;

    private Coroutine autoSpawnCoroutine;

    private void Start()
    {
        autoToggle.onValueChanged.AddListener(OnToggleChanged);
        manualButton.transform.parent.GetComponent<ButtonController>().active = true;
        manualButton.interactable = true;
    }

    public void PersonEnter()
    {
        int groupSize = Random.Range(1, 5); 
        Vector3 startPosition = new Vector3(19f, 0, -11.24f); 
        float spacing = 1.5f;

        GameObject groupObject = new GameObject("GroupController");
        GroupController groupController = groupObject.AddComponent<GroupController>();

        for (int i = 0; i < groupSize; i++)
        {
            GameObject person = people[Random.Range(0, people.Length)];
            Material skin = skinMaterials[Random.Range(0, skinMaterials.Length)];
            Material clothes = clothesMaterials[Random.Range(0, clothesMaterials.Length)];
            Material pants = pantsMaterials[Random.Range(0, pantsMaterials.Length)];
            Material hair = hairMaterials[Random.Range(0, hairMaterials.Length)];
            Material backPack = backPackMaterial[Random.Range(0, backPackMaterial.Length)];

            if (person != null)
            {
                foreach (Transform child in person.transform)
                {
                    string tagObject = child.tag;

                    if (tagObject == "skin" && skin != null)
                    {
                        Renderer renderer = child.GetComponent<Renderer>();
                        if (renderer != null)
                        {
                            renderer.material = skin;
                        }
                    }
                    else if (tagObject == "clothes" && clothes != null)
                    {
                        Renderer renderer = child.GetComponent<Renderer>();
                        if (renderer != null)
                        {
                            renderer.material = clothes;
                        }
                    }
                    else if (tagObject == "pants" && pants != null)
                    {
                        Renderer renderer = child.GetComponent<Renderer>();
                        if (renderer != null)
                        {
                            renderer.material = pants;
                        }
                    }
                    else if (tagObject == "hair" && hair != null)
                    {
                        Renderer renderer = child.GetComponent<Renderer>();
                        if (renderer != null)
                        {
                            renderer.material = hair;
                        }
                    }
                    else if (tagObject == "backPack" && backPack != null)
                    {
                        Renderer renderer = child.GetComponent<Renderer>();
                        if (renderer != null)
                        {
                            renderer.material = backPack;
                        }
                    }
                }

                Vector3 position = CalculatePosition(startPosition, groupSize, i, spacing);
                Person personInstantiated = Instantiate(person, position, Quaternion.Euler(0, -90, 0)).GetComponent<Person>();
                groupController.AddMember(personInstantiated);

                Animator animator = personInstantiated.GetComponent<Animator>();
                if (animator != null)
                {
                    animator.Play("Walk", 0, Random.Range(0f, 1f));
                }
            }
        }
    }

    private Vector3 CalculatePosition(Vector3 startPosition, int groupSize, int index, float spacing)
    {
        Vector3 offset = Vector3.zero;

        switch (groupSize)
        {
            case 1:
                offset = Vector3.zero;
                break;
            case 2:
                if (index == 0)
                    offset = new Vector3(0, 0, -spacing );
                else if (index == 1)
                    offset = new Vector3(0, 0, spacing);
                break;
            case 3:
                if (index == 0)
                    offset = new Vector3(0, 0, 0);
                else if (index == 1)
                    offset = new Vector3(spacing ,0, -spacing );
                else if (index == 2)
                    offset = new Vector3(spacing,0, spacing );
                break;
            case 4:
                if (index == 0)
                    offset = new Vector3(0, 0, 0);
                else if (index == 1)
                    offset = new Vector3(spacing,0, -spacing );
                else if (index == 2)
                    offset = new Vector3(spacing,0, spacing );
                else if (index == 3)
                    offset = new Vector3(spacing*2 , 0, 0);
                break;
        }

        return startPosition + offset;
    }
    public void OnToggleChanged(bool isOn)
    {
        if (isOn)
        {
            manualButton.interactable = false;
            manualButton.transform.parent.GetComponent<ButtonController>().active = false;
            autoSpawnCoroutine = StartCoroutine(AutoSpawnCoroutine());
        }
        else
        {
            if (autoSpawnCoroutine != null)
            {
                StopCoroutine(autoSpawnCoroutine);
                autoSpawnCoroutine = null;
            }
            manualButton.transform.parent.GetComponent<ButtonController>().active = true;
            manualButton.interactable = true;
        }
    }

    private IEnumerator AutoSpawnCoroutine()
    {

        while (true)
        {
            while (GroupController.numGroup >= 4)
            {
                yield return null;
            }
            bool isFastPattern = Random.value > 0.5f;

            if (isFastPattern)
            {
                int fastGroupCount = Random.Range(1, 3);
                for (int i = 0; i < fastGroupCount; i++)
                {
                    PersonEnter();
                    float fastDelay = Random.Range(2f, 4f);
                    yield return new WaitForSeconds(fastDelay);
                }
            }
            else
            {
                PersonEnter();
                float slowDelay = Random.Range(6f, 10f);
                yield return new WaitForSeconds(slowDelay);
                if (Random.value > 0.7f)
                {
                    slowDelay = Random.Range(5,8f);
                    yield return new WaitForSeconds(slowDelay);

                }
            }
        }
    }
}