using BepInEx;
using HarmonyLib;
using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using Photon.Pun;

[BepInPlugin("com.y17r.titannoai", "Hugetitans", "1.0.0")]
public class StandingTitanPlugin : BaseUnityPlugin
{
    private const float TargetScale = 25f;

    void Awake()
    {
        var harmony = new Harmony("com.y17r.titanstanding");
        harmony.PatchAll(typeof(TitanPatches));
        Logger.LogInfo("Hugetitans Loaded!");
    }

    public static class TitanPatches
    {
        [HarmonyPatch(typeof(TitanAI), "Start")]
        [HarmonyPostfix]
        static void Postfix_SinglePlayerScale(TitanAI __instance)
        {
            __instance.transform.localScale = new Vector3(TargetScale, TargetScale, TargetScale);
        }

        [HarmonyPatch(typeof(TitanAI_Multi), "Start")]
        [HarmonyPostfix]
        static void Postfix_MultiPlayerScale(TitanAI_Multi __instance)
        {
            __instance.transform.localScale = new Vector3(TargetScale, TargetScale, TargetScale);
        }

        [HarmonyPatch(typeof(TitanAI_Multi), "DefineTitan_RPC")]
        [HarmonyPrefix]
        static void Prefix_DefineTitanRPC(ref float _randomSize) => _randomSize = TargetScale;



        [HarmonyPatch(typeof(TitanAI), "Move_CR")]
        [HarmonyPrefix]
        static bool Prefix_Move_CR_SinglePlayer(ref IEnumerator __result, MonoBehaviour __instance)
        {
            __result = DoNothing(__instance);
            return false;
        }

        [HarmonyPatch(typeof(TitanAI_Multi), "Move_CR")]
        [HarmonyPrefix]
        static bool Prefix_Move_CR_MultiPlayer(ref IEnumerator __result, MonoBehaviour __instance)
        {
            __result = DoNothing(__instance);
            return false;
        }

        static IEnumerator DoNothing(MonoBehaviour instance)
        {
            NavMeshAgent agent = instance.GetComponent<NavMeshAgent>();
            if (agent != null)
            {
                agent.isStopped = true;
                agent.enabled = false;
            }

            Animator anim = instance.GetComponent<Animator>();
            if (anim != null)
            {
                anim.SetFloat("Multiplier", 1.0f);
                anim.Play("Idle", 0);
            }

            // Wait forever
            yield return new WaitForSeconds(100000f);
        }
    }
}
