using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomData : MonoBehaviour
{
    public bool m_DoorN = false;
    public bool m_DoorS = false;
    public bool m_DoorE = false;
    public bool m_DoorW = false;

    public void SayHello()
    {
        Debug.Log("created" + name);
    }
}
