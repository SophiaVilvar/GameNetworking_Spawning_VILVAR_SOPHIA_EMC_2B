using System.Collections.Generic;
using Unity.Netcode;
using UnityEngine;

public class NetworkSpawner : NetworkBehaviour
{
    [Header("Network Prefabs")]
    [SerializeField] private GameObject hostPrefab;   
    [SerializeField] private GameObject clientPrefab; 

    [Header("Spawn Positions")]
    [SerializeField] private Vector3 hostSpawnPos = new Vector3(-2, 1, 0);
    [SerializeField] private Vector3 clientSpawnPos = new Vector3(2, 1, 0);

    
    private Dictionary<ulong, NetworkObject> spawnedObjects = new Dictionary<ulong, NetworkObject>();

    // Titawagin sa Spawn Button
    public void RequestSpawn()
    {
        if (NetworkManager.Singleton != null)
        {
            SpawnObjectServerRpc(NetworkManager.Singleton.LocalClientId);
        }
    }

    
    public void RequestDespawn()
    {
        if (NetworkManager.Singleton != null)
        {
            DespawnObjectServerRpc(NetworkManager.Singleton.LocalClientId);
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void SpawnObjectServerRpc(ulong requestingClientId)
    {
       
        if (spawnedObjects.ContainsKey(requestingClientId) && spawnedObjects[requestingClientId] != null)
        {
            return;
        }

       
        bool isHost = (requestingClientId == NetworkManager.ServerClientId);
        GameObject prefabToSpawn = isHost ? hostPrefab : clientPrefab;
        Vector3 spawnPosition = isHost ? hostSpawnPos : clientSpawnPos;

        if (prefabToSpawn == null)
        {
            Debug.LogError("Walang Prefab na naka-assign sa NetworkSpawner!");
            return;
        }

  
        GameObject newObj = Instantiate(prefabToSpawn, spawnPosition, Quaternion.identity);
        NetworkObject netObj = newObj.GetComponent<NetworkObject>();

        if (netObj != null)
        {
           
            netObj.SpawnWithOwnership(requestingClientId);

            
            spawnedObjects[requestingClientId] = netObj;
        }
    }

    [ServerRpc(RequireOwnership = false)]
    private void DespawnObjectServerRpc(ulong requestingClientId)
    {
       
        if (spawnedObjects.TryGetValue(requestingClientId, out NetworkObject netObj) && netObj != null)
        {
          
            netObj.Despawn();

            
            spawnedObjects.Remove(requestingClientId);
        }
    }
}