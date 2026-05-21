using UnityEngine;
using Unity.WebRTC;
using UnityEngine.Networking;
using System.Collections;

public class RTSPVideoPlayer : MonoBehaviour
{
    private RTCPeerConnection pc;
    private string serverUrl = "http://YOUR_MAC_IP:8889/robot/whep"; // Replace with your Mac's local IP;

    void Start()
    {
        StartCoroutine(WebRTC.Update());
        StartCoroutine(Connect());
    }

    IEnumerator Connect()
    {
        var config = new RTCConfiguration
        {
            iceServers = new[] { new RTCIceServer { urls = new[] { "stun:stun.l.google.com:19302" } } }
        };

        pc = new RTCPeerConnection(ref config);

        pc.OnTrack = e =>
        {
            if (e.Track is VideoStreamTrack videoTrack)
            {
                videoTrack.OnVideoReceived += tex =>
                {
                    GetComponent<Renderer>().material.mainTexture = tex;
                };
            }
        };

        pc.AddTransceiver(TrackKind.Video);

        var offerOp = pc.CreateOffer();
        yield return offerOp;

        var offerDesc = offerOp.Desc;
        var localDescOp = pc.SetLocalDescription(ref offerDesc);
        yield return localDescOp;

        UnityWebRequest www = new UnityWebRequest(serverUrl, "POST");
        byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(offerDesc.sdp);
        www.uploadHandler = new UploadHandlerRaw(bodyRaw);
        www.downloadHandler = new DownloadHandlerBuffer();
        www.SetRequestHeader("Content-Type", "application/sdp");
        yield return www.SendWebRequest();

        string answerSdp = www.downloadHandler.text;
        var answerDesc = new RTCSessionDescription { type = RTCSdpType.Answer, sdp = answerSdp };
        var remoteDescOp = pc.SetRemoteDescription(ref answerDesc);
        yield return remoteDescOp;
    }

    void OnDestroy()
    {
        pc?.Close();
    }
}