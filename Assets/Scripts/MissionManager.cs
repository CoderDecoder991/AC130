using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections.Generic;

/// <summary>
/// Manages all 11 missions with cinematic story arcs, progression, and branching.
/// Each mission has a unique ID, objectives, cinematics, and completion conditions.
/// </summary>
public class MissionManager : MonoBehaviour
{
    [Header("Mission Configuration")]
    [Tooltip("Current mission index (0-10)")]
    public int currentMissionIndex = 0;

    [Tooltip("Total number of missions")]
    public int totalMissions = 11;

    [Tooltip("Whether missions are played sequentially")]
    public bool sequentialMissions = true;

    [Tooltip("Whether cinematics play at mission start/end")]
    public bool playCinematics = true;

    // Mission data structure
    [System.Serializable]
    public class MissionData
    {
        public string missionName;
        public string missionBriefing;
        public string missionObjectives;
        public string missionSuccess;
        public string missionFailure;
        public string cinematicBefore;
        public string cinematicAfter;
        public Vector3 startPosition;
        public Quaternion startRotation;
        public List<MissionObjective> objectives;
        public bool isCompleted = false;
    }

    [System.Serializable]
    public class MissionObjective
    {
        public string objectiveId;
        public string description;
        public bool isCompleted = false;
        public float targetProgress = 0f; // 0 to 1
    }

    // All mission data
    public MissionData[] missions;

    // Current mission reference
    private MissionData currentMission;

    // Events
    public System.Action<int> OnMissionStarted;
    public System.Action OnMissionCompleted;
    public System.Action OnMissionFailed;
    public System.Action<int> OnNextMission;

    void Awake()
    {
        // Initialize missions if not set
        if (missions == null || missions.Length == 0)
        {
            InitializeMissions();
        }

        // Set current mission
        currentMission = missions[currentMissionIndex];
    }

    void Start()
    {
        // Play before-cinematic if enabled
        if (playCinematics && !string.IsNullOrEmpty(currentMission.cinematicBefore))
        {
            PlayCinematic(currentMission.cinematicBefore);
        }

        // Start mission
        OnMissionStarted?.Invoke(currentMissionIndex);
        Debug.Log($"Mission {currentMissionIndex + 1} started: {currentMission.missionName}");
    }

    void InitializeMissions()
    {
        missions = new MissionData[totalMissions];

        // Mission 1: Introduction
        missions[0] = new MissionData
        {
            missionName = "Initial Takeoff",
            missionBriefing = "Welcome to the AC-130 gunship. You are part of Task Force 141. Your first patrol mission begins now.",
            missionObjectives = new List<MissionObjective>
            {
                new MissionObjective { objectiveId = "obj_01", description = "Take off and reach patrol altitude" },
                new MissionObjective { objectiveId = "obj_02", description = "Familiarize with controls" }
            },
            cinematicBefore = "cinematic_m1_intro",
            cinematicAfter = "cinematic_m1_outro"
        };

        // Mission 2: First Engagement
        missions[1] = new MissionData
        {
            missionName = "First Engagement",
            missionBriefing = "Enemy forces have been spotted. Engage targets while maintaining position.",
            missionObjectives = new List<MissionObjective>
            {
                new MissionObjective { objectiveId = "obj_11", description = "Detect and engage 5 enemy targets" },
                new MissionObjective { objectiveId = "obj_12", description = "Maintain altitude above 3000m" }
            },
            cinematicBefore = "cinematic_m2_intro",
            cinematicAfter = "cinematic_m2_outro"
        };

        // Mission 3: Convoy Interdiction
        missions[2] = new MissionData
        {
            missionName = "Convoy Interdiction",
            missionBriefing = "Intercept and destroy enemy convoy moving through the valley. Priority targets: armored vehicles.",
            missionObjectives = new List<MissionObjective>
            {
                new MissionObjective { objectiveId = "obj_21", description = "Destroy 8 armored vehicles in convoy" },
                new MissionObjective { objectiveId = "obj_22", description = "Avoid civilian casualties" }
            },
            cinematicBefore = "cinematic_m3_intro",
            cinematicAfter = "cinematic_m3_outro"
        };

        // Mission 4: Air Superiority
        missions[3] = new MissionData
        {
            missionName = "Air Superiority",
            missionBriefing = "Clear the skies of enemy aircraft threatening our forces. Engage fighter jets and helicopters.",
            missionObjectives = new List<MissionObjective>
            {
                new MissionObjective { objectiveId = "obj_31", description = "Down 3 enemy aircraft" },
                new MissionObjective { objectiveId = "obj_32", description = "Protect friendly aircraft" }
            },
            cinematicBefore = "cinematic_m4_intro",
            cinematicAfter = "cinematic_m4_outro"
        };

        // Mission 5: Bridge Destruction
        missions[4] = new MissionData
        {
            missionName = "Bridge Destruction",
            missionBriefing = "Destroy the enemy supply bridge. This is a critical chokepoint. Use the main howitzer for long-range strikes.",
            missionObjectives = new List<MissionObjective>
            {
                new MissionObjective { objectiveId = "obj_41", description = "Destroy bridge with howitzer strikes" },
                new MissionObjective { objectiveId = "obj_42", description = "Destroy 2 support vehicles" }
            },
            cinematicBefore = "cinematic_m5_intro",
            cinematicAfter = "cinematic_m5_outro"
        };

        // Mission 6: Rescue Operation
        missions[5] = new MissionData
        {
            missionName = "Rescue Operation",
            missionBriefing = "Special forces are trapped behind enemy lines. Provide close air support while extraction is prepared.",
            missionObjectives = new List<MissionObjective>
            {
                new MissionObjective { objectiveId = "obj_51", description = "Engage enemy blockers" },
                new MissionObjective { objectiveId = "obj_52", description = "Suppress fire around extraction zone" }
            },
            cinematicBefore = "cinematic_m6_intro",
            cinematicAfter = "cinematic_m6_outro"
        };

        // Mission 7: Capital City Raid
        missions[6] = new MissionData
        {
            missionName = "Capital City Raid",
            missionBriefing = "Navigate through urban airspace. Precisely strike military targets while avoiding dense city infrastructure.",
            missionObjectives = new List<MissionObjective>
            {
                new MissionObjective { objectiveId = "obj_61", description = "Strike 5 military targets in city" },
                new MissionObjective { objectiveId = "obj_62", description = "Avoid hitting civilian buildings" }
            },
            cinematicBefore = "cinematic_m7_intro",
            cinematicAfter = "cinematic_m7_outro"
        };

        // Mission 8: Missile Silo Assault
        missions[7] = new MissionData
        {
            missionName = "Missile Silo Assault",
            missionBriefing = "Neutralize the enemy's long-range missile threat. Target the silo complex with precision munitions.",
            missionObjectives = new List<MissionObjective>
            {
                new MissionObjective { objectiveId = "obj_71", description = "Destroy missile silo complex" },
                new MissionObjective { objectiveId = "obj_72", description = "Destroy radar installations" }
            },
            cinematicBefore = "cinematic_m8_intro",
            cinematicAfter = "cinematic_m8_outro"
        };

        // Mission 9: VIP Extraction
        missions[8] = new MissionData
        {
            missionName = "VIP Extraction",
            missionBriefing = "Extract a high-value intelligence officer from enemy territory. Provide covering fire during extraction.",
            missionObjectives = new List<MissionObjective>
            {
                new MissionObjective { objectiveId = "obj_81", description = "Suppress enemy fire around extraction point" },
                new MissionObjective { objectiveId = "obj_82", description = "Maintain protective circle during VIP exit" }
            },
            cinematicBefore = "cinematic_m9_intro",
            cinematicAfter = "cinematic_m9_outro"
        };

        // Mission 10: Final Stand
        missions[9] = new MissionData
        {
            missionName = "Final Stand",
            missionBriefing = "The last mission. Defend the perimeter against overwhelming enemy forces. This is the final stand.",
            missionObjectives = new List<MissionObjective>
            {
                new MissionObjective { objectiveId = "obj_91", description = "Survive 5 waves of enemy attacks" },
                new MissionObjective { objectiveId = "obj_92", description = "Eliminate final boss target" }
            },
            cinematicBefore = "cinematic_m10_intro",
            cinematicAfter = "cinematic_m10_outro"
        };

        // Mission 11: Air Support - Cartel Warehouse Raid (NEW)
        missions[10] = new MissionData
        {
            missionName = "Air Support - Cartel Warehouse",
            missionBriefing = "Ground team is moving to capture the cartel leader at his warehouse complex. Multiple enemies are fortified inside and outside the compound. Your AC-130 gunship provides critical air support to suppress enemy fire and illuminate targets for the ground team's assault.",
            missionObjectives = new List<MissionObjective>
            {
                new MissionObjective { objectiveId = "obj_101", description = "Suppress enemy positions around warehouse compound" },
                new MissionObjective { objectiveId = "obj_102", description = "Illuminate target areas with searchlights for ground team" },
                new MissionObjective { objectiveId = "obj_103", description = "Destroy enemy technical vehicles attempting to escape" },
                new MissionObjective { objectiveId = "obj_104", description = "Protect the ground team's extraction vehicle" }
            },
            cinematicBefore = "cinematic_m11_intro",
            cinematicAfter = "cinematic_m11_outro"
        };
    }

    /// <summary>
    /// Start the current mission
    /// </summary>
    public void StartMission()
    {
        if (currentMission == null) return;

        // Reset mission state
        currentMission.isCompleted = false;
        foreach (var obj in currentMission.objectives)
        {
            obj.isCompleted = false;
        }

        // Reset AC-130 position
        ResetAC130Position();

        // Play before-cinematic
        if (playCinematics && !string.IsNullOrEmpty(currentMission.cinematicBefore))
        {
            PlayCinematic(currentMission.cinematicBefore);
        }
        else
        {
            OnMissionStarted?.Invoke(currentMissionIndex);
        }
    }

    /// <summary>
    /// Complete the current mission successfully
    /// </summary>
    public void CompleteMission()
    {
        if (currentMission == null) return;

        currentMission.isCompleted = true;
        foreach (var obj in currentMission.objectives)
        {
            obj.isCompleted = true;
        }

        Debug.Log($"Mission {currentMissionIndex + 1} completed: {currentMission.missionName}");

        // Play after-cinematic
        if (playCinematics && !string.IsNullOrEmpty(currentMission.cinematicAfter))
        {
            PlayCinematic(currentMission.cinematicAfter);
        }
        else
        {
            OnMissionCompleted?.Invoke();
        }

        // Advance to next mission
        AdvanceMission();
    }

    /// <summary>
    /// Fail the current mission
    /// </summary>
    public void FailMission()
    {
        if (currentMission == null) return;

        Debug.Log($"Mission {currentMissionIndex + 1} failed: {currentMission.missionFailure}");

        // Play failure cinematic
        if (playCinematics && !string.IsNullOrEmpty(currentMission.missionFailure))
        {
            PlayCinematic(currentMission.cinematicAfter + "_fail");
        }

        OnMissionFailed?.Invoke();

        // Either restart or game over depending on configuration
        if (currentMissionIndex < totalMissions - 1)
        {
            RestartMission();
        }
        else
        {
            EndGame();
        }
    }

    /// <summary>
    /// Advance to next mission or end game
    /// </summary>
    public void AdvanceMission()
    {
        currentMissionIndex++;

        if (currentMissionIndex < totalMissions)
        {
            currentMission = missions[currentMissionIndex];
            StartMission();
        }
        else
        {
            // All missions complete
            EndGame();
        }
    }

    /// <summary>
    /// Restart current mission
    /// </summary>
    public void RestartMission()
    {
        // Reset and restart current mission
        currentMission.isCompleted = false;
        foreach (var obj in currentMission.objectives)
        {
            obj.isCompleted = false;
        }
        ResetAC130Position();
        StartMission();
    }

    /// <summary>
    /// End the game (show credits, etc.)
    /// </summary>
    public void EndGame()
    {
        Debug.Log("All missions completed! Showing end credits...");
        // Could transition to credits scene
        SceneManager.LoadScene("CreditsScene");
    }

    /// <summary>
    /// Reset AC-130 to starting position
    /// </summary>
    private void ResetAC130Position()
    {
        if (currentMission != null)
        {
            transform.position = currentMission.startPosition;
            transform.rotation = currentMission.startRotation;
        }
    }

    /// <summary>
    /// Play a cinematic by name
    /// </summary>
    private void PlayCinematic(string cinematicName)
    {
        Debug.Log($"Playing cinematic: {cinematicName}");
        // In a full implementation, this would load and play an actual cinematic
        // For now, just log the name
    }

    /// <summary>
    /// Mark an objective as completed
    /// </summary>
    public void MarkObjectiveCompleted(string objectiveId)
    {
        foreach (var mission in missions)
        {
            foreach (var obj in mission.objectives)
            {
                if (obj.objectiveId == objectiveId)
                {
                    obj.isCompleted = true;
                    CheckMissionCompletion();
                    return;
                }
            }
        }
    }

    /// <summary>
    /// Check if all objectives for current mission are complete
    /// </summary>
    private void CheckMissionCompletion()
    {
        if (currentMission == null) return;

        bool allComplete = true;
        foreach (var obj in currentMission.objectives)
        {
            if (!obj.isComplete)
            {
                allComplete = false;
                break;
            }
        }

        if (allComplete)
        {
            CompleteMission();
        }
    }
}