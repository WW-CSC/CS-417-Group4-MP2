# Zijian animal farm integration

Use `Zijian_Farm_Test_TEMP.prefab` to bring the whole farm into a host scene. It contains the animals, workshop, building yard, hay, ground and perimeter. It adds no camera or XR rig. Keep its scale at (1, 1, 1); move or rotate the root to position the area.

The host needs one XR Origin with left/right Near-Far Interactors and working UI Press actions, plus an EventSystem configured for XR UI. `FarmTestSceneBinding` connects the building yard to those controllers. Assign its Host Rig explicitly if the host contains multiple rigs.

## Entrance and road

The south boundary has an approximately four-metre opening centred at farm-local `(0, 0, -13.8)`. Wooden gate leaves are fixed open; they do not need interaction to enter. Fence colliders are split around the opening.

The solid road runs from local `z = -20` to `z = -2`, centred on `x = 0`, and joins the existing farm path. Connect a teammate's road to `Zijian Farm Land/RoadConnection` at local `(0, 0, -20)`. Transform that point through the farm root when the farm is moved or rotated. The other perimeter sides remain closed.

`FarmLandBoundary.prefab` supplies the entrance to both the standalone scene and this integration prefab. `Zijian_root.prefab` alone is only the animal-pen area, not the complete farm.

## Pest damage contract for Adhav

`Zijian.FarmAnimal` owns health. Call `TakeDamage(float amount)` on the animal found through the contacted collider:

```csharp
void OnCollisionEnter(Collision collision)
{
    var animal = collision.collider.GetComponentInParent<Zijian.FarmAnimal>();
    if (animal != null)
        animal.TakeDamage(10f);
}
```

For a trigger-based pest, use `OnTriggerEnter(Collider other)` and `other.GetComponentInParent<Zijian.FarmAnimal>()` instead. Choose the callback that matches the pest's collider setup. Unity physics requires the appropriate Rigidbody/collider configuration; use the pest's Rigidbody, and confirm the physics layers interact.

The pest owns target selection, movement, damage amount and attack cooldown. For repeated contact attacks, rate-limit hits per target so multiple colliders or physics callbacks do not drain HP every frame. This farm update exposes the receiver; it does not modify Adhav's enemies or route them into the pens.

- Positive finite damage reduces HP, clamped to zero, and returns true.
- Invalid damage, uninitialized preview animals, disabled animals and animals already at zero HP return false.
- Hunger and thirst still decline and reduce production to 50% when depleted, but never reduce HP.
- At zero HP, production immediately resets and collection stops. The animal remains in place.
- Existing medicine restores health and allows production to restart.
- The animal dashboard and overhead warning read the same Health value, so damage needs no separate UI update.

Smoke test: harvest a ready product, hit each animal, confirm its HP decreases, let needs reach zero and confirm HP stays constant, apply lethal damage and confirm collection stops, then give medicine and confirm production resumes.
