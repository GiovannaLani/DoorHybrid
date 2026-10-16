using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using System.Runtime.InteropServices;
public class CloseOpenDoor : MonoBehaviour
{
    public enum DoorState
    {
        OPENING, CLOSING, STILL
    }

    public DoorState doorState = DoorState.STILL;

    public int doorOpened;
    public int doorClosed;
    public int personWaiting = 0;

    string message;

    private int prevDoorOpened;
    private int prevDoorClosed;
    private int prevPersonWaiting;

    public SensorLight sensor;
    public RotateSubmarineBlades motor;

    public ParticleSystem smoke;
    public ParticleSystem fire;

    public Material motorMaterial;
    public TMP_Text motorText;
    public Material doorOpenMaterial;
    public TMP_Text doorOpenText;
    public Material doorCloseMaterial;
    public TMP_Text doorCloseText;
    public Color neutralColor;
    public Color onColor;
    public Color offColor;

    public ParticleSystem errorParticle1;
    public ParticleSystem errorParticle2;

    private bool isBroken = false;

    private bool simulationInitialized = false;

    private IEnumerator StartSimulation()
    {
        StopParticles(smoke, fire);

        yield return new WaitForSeconds(2f);

        simulationInitialized = true;
    }

    private void Start()
    {
        StopParticles(smoke, fire);
        prevDoorOpened = doorOpened;
        prevDoorClosed = doorClosed;
        prevPersonWaiting = personWaiting;

#if UNITY_WEBGL && !UNITY_EDITOR
            Application.ExternalCall("handleMessageFromUnity", message);
#endif

        StartCoroutine(StartSimulation());

    }

    public void UpdateDoor(string messageBit)
    {
        string[] bits = messageBit.Split('&');
        int bit1 = int.Parse(bits[0]);
        int bit2 = int.Parse(bits[1]);

        SetMotorUI(bit1, bit2);

        if(bit1 == 0 && bit2 == 0)
        {
            HandleStill();
        }
        else if (bit1 == 1 && bit2 == 0)
        {
            HandleOpening(bit1, bit2);
        }
        else if (bit1 == 0 && bit2 == 1)
        {
            HandleClosing(bit1, bit2);
        }
        if (bit1 == 1 && bit2 == 1)
        {
            HandleError(bit1, bit2);
        }
        else
        {
            StopIfPlaying(fire);
        }
    }
    private void HandleStill()
    {
        doorState = DoorState.STILL;
        motor.rotate = false;
        StopSmokeDelay();
        NothingDoor();
    }
    private void HandleOpening(int bit1, int bit2)
    {
        doorState = DoorState.OPENING;
        motor.rotate = true;
        OpenDoor();
        HandleSmokeCondition(doorOpened == 1, bit1, bit2);
    }

    private void HandleClosing(int bit1, int bit2)
    {
        doorState = DoorState.CLOSING;
        motor.rotate = true;
        CloseDoor();
        HandleSmokeCondition(doorClosed == 1, bit1, bit2);
    }

    private void HandleError(int bit1, int bit2)
    {
        doorState = DoorState.STILL;
        motor.rotate = false;
        StopSmokeDelay();
        StartFireDelay(bit1, bit2);
        NothingDoor();
    }

    private void StopIfPlaying(ParticleSystem ps)
    {
        if (ps.isPlaying)
            ps.Stop();
    }

    private void StopSmokeDelay()
    {
        if (smokeCoroutine != null)
        {
            StopCoroutine(smokeCoroutine);
            smokeCoroutine = null;
        }

        StopIfPlaying(smoke);
    }

    private void StopParticles(params ParticleSystem[] systems)
    {
        foreach (var ps in systems)
            if (ps.isPlaying)
                ps.Stop();
    }

    private void StartSmokeDelay(int bit1, int bit2)
    {
        if (!simulationInitialized)
            return;

        if (smokeCoroutine == null)
            smokeCoroutine = StartCoroutine(SmokeDelay(bit1, bit2));
    }

    private void HandleSmokeCondition(bool condition, int bit1, int bit2)
    {
        if (condition)
            StartSmokeDelay(bit1, bit2);
        else
            StopSmokeDelay();
    }

    private IEnumerator SmokeDelay(int bit1, int bit2)
    {
        yield return new WaitForSeconds(2.5f);
        if ((bit1 == 1 && bit2 == 0 && doorState == DoorState.OPENING && doorOpened == 1)|| (bit1 == 0 && bit2 == 1 &&  doorState == DoorState.CLOSING && doorClosed == 1))
        {
            if (!smoke.isPlaying)
                smoke.Play();
        }
        smokeCoroutine = null;
    }
    private void StartFireDelay(int bit1, int bit2)
    {
        if (fireCoroutine == null)
            fireCoroutine = StartCoroutine(FireDelay(bit1, bit2));
    }
    private IEnumerator FireDelay(int bit1, int bit2)
    {
        yield return new WaitForSeconds(1f);

        if (bit1 == 1 && bit2 == 1 && doorState == DoorState.STILL)
        {
            if (!fire.isPlaying)
                fire.Play();
        }
        fireCoroutine = null;
    }
    public void SetMotorUI(int bit1, int bit2)
    {
        motorText.text = bit2.ToString() + bit1.ToString();

        if (bit1 == 0 && bit2 == 0)
            motorMaterial.color = neutralColor;
        else if (bit1 == 1 && bit2 == 0)
            motorMaterial.color = onColor;
        else
            motorMaterial.color = offColor;
    }

    private void UpdateDoorUI()
    {
        doorOpenText.text = doorOpened.ToString();
        doorOpenMaterial.color = doorOpened == 1 ? onColor : neutralColor;

        doorCloseText.text = doorClosed.ToString();
        doorCloseMaterial.color = doorClosed == 1 ? onColor : neutralColor;
    }
        
    void Update()
    {
        if (!isBroken)
        {
            doorOpened = doorController.isOpened ? 1 : 0;
            doorClosed = doorController.isClosed ? 1 : 0;
        }

        UpdateDoorUI();

        if (doorState == DoorState.OPENING && doorOpened == 1)
            StartSmokeDelay(1, 0);
        else if (doorState == DoorState.CLOSING && doorClosed == 1)
            StartSmokeDelay(0, 1);

        if (HasStateChanged())
            SendStateMessage();
    }
    private bool HasStateChanged()
    {
        return doorOpened != prevDoorOpened || doorClosed != prevDoorClosed || personWaiting != prevPersonWaiting;
    }

    private void SendStateMessage()
    {
        prevDoorOpened = doorOpened;
        prevDoorClosed = doorClosed;
        prevPersonWaiting = personWaiting;

        message = doorOpened + "&" + doorClosed + "&" + personWaiting;

        #if UNITY_WEBGL && !UNITY_EDITOR
            Application.ExternalCall("handleMessageFromUnity", message);
        #endif
    }

    private Coroutine smokeCoroutine;
    private Coroutine fireCoroutine;

    public DoorController doorController;
    public void OpenDoor() => doorController.OpenDoor();
    public void CloseDoor() => doorController.CloseDoor();
    public void NothingDoor() => doorController.NothingDoor();

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<Person>(out _))
        {
            sensor.isDetecting = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent<Person>(out _))
        {
            sensor.isDetecting = false;
        }
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.TryGetComponent<Person>(out _))
        {
            sensor.isDetecting = true;
        }
    }
    public void SendErrorMessage()
    {
        errorParticle2.Play();
        errorParticle1.Play();
        isBroken = true;
        doorClosed = 1;
        doorOpened = 1;
        UpdateDoorUI();
        message = doorOpened + "&" + doorClosed + "&" + personWaiting;

        #if UNITY_WEBGL && !UNITY_EDITOR
                Application.ExternalCall("handleMessageFromUnity", message);
        #endif
    }

    public void Reset()
    {
        isBroken = false;

        #if UNITY_WEBGL && !UNITY_EDITOR
                Application.ExternalCall("handleMessageFromUnity", message);
        #endif
    }
}