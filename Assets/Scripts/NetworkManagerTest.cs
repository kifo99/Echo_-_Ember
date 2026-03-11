using UnityEngine;
using PurrNet;

public class NetworkManagerTest : NetworkIdentity
{
  [SerializeField] private NetworkIdentity _networkIdentity;

  // private void Awake()
  // {

  // }
  // private void Start()
  // {

  // }

  protected override void OnSpawned(bool asServer)
  {
    base.OnSpawned(asServer);

    if (!asServer) return;

    Instantiate(_networkIdentity, Vector3.zero, Quaternion.identity);
  }
}
