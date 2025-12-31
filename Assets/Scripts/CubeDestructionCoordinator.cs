using UnityEngine;

public class CubeDestructionCoordinator : MonoBehaviour
{
    private const int MinNewCubes = 2;
    private const int MaxNewCubes = 6;

    private const float InitialSplitChance = 2f;
    private const float InitialForceMultiplier = 0.5f;
    private const float ClickForceMultiplier = 0.5f;
    private const float NewCubesForceMultiplier = 1.5f;

    [SerializeField] private CubeSpawner spawner;
    [SerializeField] private CubeExploder exploder;
    [SerializeField] private CubeScaleCalculator scaleCalculator;
    [SerializeField] private CubePositionCalculator positionCalculator;
    [SerializeField] private RaycastService raycastService;

    [SerializeField] private float initialScale = 2f;
    [SerializeField] private float initialExplosionDelay = 0.5f;

    private Cube initialCube;

    private void Awake()
    {
        raycastService.OnHitDetected += HandleRaycastHit;
    }

    private void OnDestroy()
    {
        raycastService.OnHitDetected -= HandleRaycastHit;
    }

    private void Start()
    {
        SpawnInitialCube();
    }

    private void SpawnInitialCube()
    {
        initialCube = spawner.SpawnInitial();
        if (initialCube == null) return;

        spawner.InitializeCube(initialCube, InitialSplitChance, initialScale);
        ExplodeInitialCube(initialCube);
    }

    private void ExplodeInitialCube(Cube cube)
    {
        if (cube == null) return;

        exploder.ExplodeCube(cube, cube.Position + Vector3.up * 2f, InitialForceMultiplier);
    }

    private void HandleRaycastHit(RaycastHit hit)
    {
        if (!hit.collider.TryGetComponent(out Cube cube))
            return;

        HandleCubeClick(cube);
    }

    private void HandleCubeClick(Cube cube)
    {
        exploder.ExplodeCube(cube, cube.Position, ClickForceMultiplier);

        bool willSplit = Random.value <= cube.SplitChance;

        if (willSplit)
        {
            SplitCube(cube);
            Destroy(cube.gameObject, 0.1f);
        }
        else
        {
            ExplodeNearbyCubes(cube);
            Destroy(cube.gameObject, 0.1f);
        }
    }

    private void SplitCube(Cube parent)
    {
        int count = Random.Range(MinNewCubes, MaxNewCubes + 1);
        Vector3[] positions = positionCalculator.CalculateSplitPositions(parent.Position, count);

        Cube[] cubes = new Cube[count];

        for (int i = 0; i < count; i++)
        {
            cubes[i] = spawner.Spawn(positions[i]);
            spawner.InitializeCube(cubes[i], parent.SplitChance, scaleCalculator.GetNextScale(parent.Scale));
        }

        exploder.ExplodeCubes(cubes, parent.Position, NewCubesForceMultiplier);
    }

    private void ExplodeNearbyCubes(Cube centerCube)
    {
        float baseRadius = 3f;
        float baseForce = 5f;

        Cube[] allCubes = Object.FindObjectsByType<Cube>(FindObjectsSortMode.None);

        foreach (Cube other in allCubes)
        {
            if (other == centerCube)
                continue;

            Vector3 toOther = other.Position - centerCube.Position;
            float distanceSqr = toOther.sqrMagnitude;

            float radius = baseRadius / centerCube.Scale;
            float radiusSqr = radius * radius;

            if (distanceSqr <= radiusSqr)
            {
                float distanceFactor = 1f - (distanceSqr / radiusSqr);
                float force = baseForce * distanceFactor * (1f / centerCube.Scale);

                Vector3 direction = toOther.normalized;
                direction.y += 0.5f;
                other.ApplyForce(direction, force);
            }
        }
    }
}
