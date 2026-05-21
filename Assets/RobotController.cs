using UnityEngine;
using System.Net.Sockets;
using System.Text;

public class RobotController : MonoBehaviour
{
    private UdpClient udpClient;
    private string macIP = "YOUR_MAC_IP"; // Replace with your Mac's local IP
    private int port = 9999;
    public MinimapController minimap;

    void Start()
    {
        udpClient = new UdpClient();
    }

    public void OnRightFistBump()
    {
        SendCommand("LEFT");
    }

    public void OnRightPalmUp()
    {
        SendCommand("RIGHT");
    }

    public void OnRightGestureEnd()
    {
    }

    public void OnLeftFistBump()
    {
        SendCommand("FORWARD");
    }

    public void OnLeftPalmUp()
    {
        SendCommand("BACKWARD");
    }

    public void OnLeftGestureEnd()
    {
        SendCommand("STOP");
    }

    void SendCommand(string command)
    {
        byte[] data = Encoding.UTF8.GetBytes(command);
        udpClient.Send(data, data.Length, macIP, port);
        Debug.Log("Sent: " + command);
        
        if (minimap != null && command != "STOP")
            minimap.UpdatePosition(command);
    }

    void OnDestroy()
    {
        udpClient?.Close();
    }
}