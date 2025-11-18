using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveLoadData : MonoBehaviour
{
    // Start is called before the first frame update
    [SerializeField] private List<GameObject> availablePrefabs;

    public void SaveRoomData()
    {
        // Get existing user data first

        // Find all placed objects in scene
        PlaceableObject[] allPlaceableObjects = FindObjectsOfType<PlaceableObject>();
        List<PlacedObjectData> placedObjectsList = new List<PlacedObjectData>();

        foreach (PlaceableObject obj in allPlaceableObjects)
        {
            if (obj.IsPlaced()) // Only save placed objects
            {
                PlacedObjectData data = new PlacedObjectData();

                // Store object info
                data.objectName = obj.gameObject.name.Replace("(Clone)", "");
                data.posX = obj.transform.position.x;
                data.posY = obj.transform.position.y;
                data.posZ = obj.transform.position.z;
                data.rotX = obj.transform.rotation.x;
                data.rotY = obj.transform.rotation.y;
                data.rotZ = obj.transform.rotation.z;
                data.rotW = obj.transform.rotation.w;
                data.scaleX = obj.transform.localScale.x;
                data.scaleY = obj.transform.localScale.y;
                data.scaleZ = obj.transform.localScale.z;

                placedObjectsList.Add(data);
            }
        }



        // Update user data with placed objects
        GameManager.Instance.SaveCustomRommData(placedObjectsList);

        Debug.Log("SaveData Ke ====== : " + placedObjectsList.Count);

        // Save complete user data (including your existing data)
    }

    public void LoadRoomData()
    {
        Debug.Log("=== STARTING LOAD ROOM DATA ===");

        // Load user data
        UserGameData userData = GameManager.Instance.currentUserGameData;

        if (userData.hasData)
        {
            Debug.Log("User data found - hasData: " + userData.hasData);

            if (userData.placedObjects != null && userData.placedObjects.Length > 0)
            {
                Debug.Log("Found " + userData.placedObjects.Length + " saved objects");

                // Clear existing placed objects first
                ClearAllPlacedObjects();

                // Restore each object
                int successCount = 0;
                int failCount = 0;

                foreach (PlacedObjectData data in userData.placedObjects)
                {
                    Debug.Log("Trying to restore object: " + data.objectName);

                    if (RestorePlacedObject(data))
                    {
                        successCount++;
                        Debug.Log("✅ Successfully restored: " + data.objectName);
                    }
                    else
                    {
                        failCount++;
                        Debug.LogError("❌ Failed to restore: " + data.objectName);
                    }
                }

                Debug.Log($"=== LOAD COMPLETE === Success: {successCount}, Failed: {failCount}");
            }
            else
            {
                Debug.Log("No placed objects found in save data");
            }
        }
        else
        {
            Debug.Log("No user data found or hasData is false");
        }
    }

    bool RestorePlacedObject(PlacedObjectData data)
    {
        // Find the prefab by name
        GameObject prefabToSpawn = GetPrefabByName(data.objectName);

        if (prefabToSpawn == null)
        {
            Debug.LogError("Prefab not found for: " + data.objectName + ". Check availablePrefabs array!");
            return false;
        }

        try
        {
            // Instantiate object
            GameObject restoredObject = Instantiate(prefabToSpawn);
            Scene targetScene = SceneManager.GetSceneByName("HomeBaseScene");


            // Set position
            Vector3 position = new Vector3(data.posX, data.posY, data.posZ);
            restoredObject.transform.position = position;
            Debug.Log("Position set: " + position);

            // Set rotation
            Quaternion rotation = new Quaternion(data.rotX, data.rotY, data.rotZ, data.rotW);
            restoredObject.transform.rotation = rotation;

            // Set scale
            Vector3 scale = new Vector3(data.scaleX, data.scaleY, data.scaleZ);
            restoredObject.transform.localScale = scale;

            // Get and configure PlaceableObject script
            // ADD PlaceableObject script if it doesn't exist (same as during placement)
            PlaceableObject placeableScript = restoredObject.GetComponent<PlaceableObject>();
            if (placeableScript == null)
            {
                placeableScript = restoredObject.AddComponent<PlaceableObject>();

                Debug.Log("Added PlaceableObject script to restored object: " + data.objectName);
            }

            // Mark as placed (this will restore original material and set collider properly)
            placeableScript.SetPlaced(true);
            placeableScript.SetGrounded(true);
            if (targetScene.isLoaded)
            {
                // Move object into that scene
                SceneManager.MoveGameObjectToScene(restoredObject, targetScene);
            }
            else
            {
                Debug.LogError("Scene " + "HomeBaseScene" + " is not loaded!");
            }
            Debug.Log("Object successfully restored: " + data.objectName + " at " + position);
            return true;
        }
        catch (System.Exception e)
        {
            Debug.LogError("Error restoring object " + data.objectName + ": " + e.Message);
            return false;
        }
    }



    void ClearAllPlacedObjects()
    {
        Debug.Log("Clearing existing placed objects...");

        PlaceableObject[] allPlaceableObjects = FindObjectsOfType<PlaceableObject>();
        int clearedCount = 0;

        foreach (PlaceableObject obj in allPlaceableObjects)
        {
            if (obj.IsPlaced())
            {
                Destroy(obj.gameObject);
                clearedCount++;
            }
        }

        Debug.Log("Cleared " + clearedCount + " existing objects");
    }

    GameObject GetPrefabByName(string objectName)
    {
        Debug.Log("Looking for prefab: " + objectName);
        Debug.Log("Available prefabs count: " + (availablePrefabs != null ? availablePrefabs.Count : 0));

        if (availablePrefabs == null)
        {
            Debug.LogError("availablePrefabs array is null! Please assign prefabs in inspector.");
            return null;
        }

        foreach (GameObject prefab in availablePrefabs)
        {
            if (prefab == null) continue;

            Debug.Log("Checking prefab: " + prefab.name + " vs " + objectName);

            if (prefab.name == objectName)
            {
                Debug.Log("✅ Found matching prefab: " + prefab.name);
                return prefab;
            }
        }

        Debug.LogError("❌ Prefab not found: " + objectName);
        Debug.Log("Available prefabs:");
        foreach (GameObject prefab in availablePrefabs)
        {
            if (prefab != null)
                Debug.Log("  - " + prefab.name);
        }

        return null;
    }



    public void TestLoad()
    {
        Debug.Log("======== LOAD DATA ========");
    }



}

[System.Serializable]
public class PlacedObjectData
{
    public string objectName;           // Name of the prefab
    public float posX, posY, posZ;      // Position
    public float rotX, rotY, rotZ, rotW; // Rotation (Quaternion)
    public float scaleX, scaleY, scaleZ; // Scale
}



