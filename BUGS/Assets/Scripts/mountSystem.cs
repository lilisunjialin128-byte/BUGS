using UnityEngine;

public class mountSystem : MonoBehaviour
{
    [Header ("Key")]
    public KeyCode key = KeyCode.X;
    public Transform player, seat, dismount;
    public GameObject mountCam;
    public float range = 3f;
    private bool mounted;

    void Update()
    {
        if (!Input.GetKeyDown(key)) return;
        if (mounted || Vector3.Distance(player.position, transform.position) <= range) Set(!mounted);
    }

    void Set(bool on)
    {
        mounted = on;
        var cc = player.GetComponent<CharacterController>();
        cc.enabled = false;
        player.GetComponent<inputManager>().enabled = !on;
        GetComponent<inputManager>().enabled = on;
        player.SetParent(on ? seat : null);
        player.SetPositionAndRotation(on ? seat.position : dismount.position, on ? seat.rotation : Quaternion.Euler(0, transform.eulerAngles.y, 0));
        cc.enabled = !on;
        CameraManager.I.Switch(on ? mountCam : null);
    }
}
