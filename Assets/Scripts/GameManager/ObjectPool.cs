using System.Collections.Generic;
using UnityEngine;

public class ObjectPool : MonoBehaviour
{
    [SerializeField] private int _amountToCreate;
    [SerializeField] public GameObject PoolObject;


    //Rewrite using Queue later if shi get tough
    List<GameObject> createdObjects = new();

    int index;

    private void Awake()
    {
        for (int i = 0; i < _amountToCreate; i++)
        {
            CreateObject();
        }
    }

    GameObject CreateObject()
    {
        GameObject createdObject = Instantiate(PoolObject, transform);
        createdObjects.Add(createdObject);
        return createdObject;
    }

    public GameObject GetObject()
    {
        for (int i = 0; i < createdObjects.Count; i++)
        {
            if (createdObjects[index].activeInHierarchy == false)
            {
                return createdObjects[index];
            }

            index++;

            if (index >= createdObjects.Count)
            {
                index = 0;
            }
        }
        return CreateObject();
    }

    public void ReturnObject(GameObject gameObject)
    {
        gameObject.transform.SetParent(transform);
        gameObject.SetActive(false);
    }
}
