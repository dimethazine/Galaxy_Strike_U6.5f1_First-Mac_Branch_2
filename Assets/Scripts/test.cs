// using UnityEngine;

// public class DoorController : MonoBehaviour
// {
//   [Header("References")]
//   public Transform door;       // Fridge door object
//   public Transform doorHinge;      // Hinge for the door door

//   [Header("Settings")]
//   public float maxOpenAngle = 90f;   // Maximum angle the doors can open
//   public float sensitivity = 0.1f;  // Sensitivity of mouse drag

//   private bool InitialDoorAngle =
//   private bool isDraggingDoor = false;
//   private float initialDoorAngle = 0f;
//   private Vector3 initialMousePosition;

//   void Update()
//   {
//     HandleDoorDrag(door, doorHinge, ref isDraggingDoor, ref initialDoorAngle);
//   }

//   private void HandleDoorDrag(Transform door, Transform hinge, ref bool isDragging, ref float initialAngle)
//   {
//     // Detect mouse down on the door
//     if (Input.GetMouseButtonDown(0))
//     {
//       Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
//       if (Physics.Raycast(ray, out RaycastHit hit) && hit.transform == door)
//       {
//         isDragging = true;
//         initialMousePosition = Input.mousePosition;
//         initialAngle = GetDoorAngle(door, hinge);
//       }
//     }

//     // Handle mouse dragging
//     if (Input.GetMouseButton(0) && isDragging)
//     {
//       Vector3 mouseDelta = Input.mousePosition - initialMousePosition;
//       float angleDelta = mouseDelta.x * sensitivity; // Horizontal drag controls the rotation

//       float newAngle = Mathf.Clamp(initialAngle + angleDelta, 0f, maxOpenAngle);
//       door.localRotation = Quaternion.Euler(0f, newAngle, 0f);
//     }

//     // Stop dragging on mouse release
//     if (Input.GetMouseButtonUp(0))
//     {
//       isDragging = false;
//     }
//   }

//   private float GetDoorAngle(Transform door, Transform hinge)
//   {
//     // Calculate the current angle of the door relative to the hinge
//     Vector3 hingeToDoor = door.position - hinge.position;
//     return Vector3.SignedAngle(Vector3.forward, hingeToDoor, Vector3.up);
//   }
// }
