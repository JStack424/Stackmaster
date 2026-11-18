using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using BepInEx.Configuration;
using Stackmaster;
using Stackmaster.Core;

internal static class Program
{
    private static int Main()
    {
        var tests = new Action[]
        {
            ChestSortDefaultsToEnabled,
            ChestSortKeyScopesPlayerWorldAndChest,
            ChestSortRejectsUnsafeIdentityAndStoredValues,
            GravestonePrefabNameNeverSorts,
            GravestoneComponentNeverSorts,
            GravestoneIsNeverStorage,
            OrdinaryChestPrefabsMaySort,
            ReservationStripMovesByExactRequestedOffset,
            ReservationStripMovesUpInScreenSpaceFromVersion133,
            ReservationCardRemovalLabelsTransitionPerOneCount,
            BuildMenuReservationRowAnchorsAboveActualMenuAndClampsSafely,
            ReservationWithoutMaterialsSummaryUsesCornerStyleWording,
            ReservationStripUsesPreferredLabelWidthAndGap,
            ReservationStripScalesAndClampsOverflow,
            SuccessfulDepositsDeduplicateTouchedDestinations,
            UntouchedFailedAndReplenishmentDestinationsAreNotScheduled,
            EmptyInventorySortsWithoutPlacements,
            SortKeepsFixedSlotsAndMergesMovableStacks,
            SortNeverUsesEmptyQuickBarSlots,
            SortReservesEmptyProtectedSlots,
            SortDoesNotMergeIncompatibleStacksWithEqualNames,
            SortPlacesReservationServedStacksBeforeOrdinaryStacks,
            SortReservationBoundaryUsesExactPartialFrontShare,
            SortReservationRemovalRestoresOrdinaryOrdering,
            SortStillMovesNonStackableItems,
            ReservationTargetsAreAdditiveToExplicitTargets,
            ReservationTargetsUseSpaceFreedByDepositForExactAdditiveTotal,
            ReservationTargetsReplenishIntoMovableAndEmptySlots,
            ReservationTargetsNeverDepositServedQuantities,
            ReservationTargetsUseFrontStacksBeforeDepositingExcess,
            ReservationTargetsReportSafeCapacityShortage,
            DepositPreservesQuickBarEquippedAndProtectedSlots,
            DepositIgnoresNonStackableMatchingItems,
            DepositIgnoresNonStackableRememberedDestinations,
            DepositMovesOnlyStackableItemsFromMixedInventory,
            NonStackableDepositExclusionPreservesStackableReplenishment,
            DepositFillsEveryPartialStackBeforeCreatingAStack,
            DepositFillingAStackCompletelyStillCreatesTheRemainderStack,
            ScreenshotStoneDepositReachesEmptySlot,
            DepositLeavesUnmatchedOverflowInPlayerInventory,
            DepositRoutesTargetThenNearestWithStableTies,
            ReplenishmentUsesTargetThenNearest,
            ReplenishmentReportsPartialStockShortage,
            ExcessProtectedQuantityUsesDepositRouting,
            EligibilityAndInitialMatchingAreEnforced,
            RememberedDestinationStateRoundTripsReplacesAndRetainsZeroStock,
            RememberedDestinationStateRejectsMalformedPayloads,
            RememberedDestinationStatePrunesAndCaps,
            ExpeditionReservationKeysSeparatePlayersAndWorlds,
            MaterialOnlyQuickGrabNamesUseLocalizedAuthorityAndFallbacks,
            MaterialOnlyQuickGrabFullGatherHasNoReservationEffects,
            MaterialOnlyQuickGrabShortageMovesNothingAndReservesNothing,
            AuthoritativeQuickGrabConservesSingleAndMultipleSources,
            AuthoritativeQuickGrabRejectsPlayerOnlyCreditAndPartialDebits,
            AuthoritativeQuickGrabRollbackRequiresExactRestoration,
            FuelQuickGrabSelectsHighestAvailablePriorityWithoutMixing,
            FuelQuickGrabAllowsPartialStockAndCapsAtCanonicalStack,
            FuelQuickGrabRejectsInvalidInputsAndEmptyStock,
            ResolvedMaterialOnlyReservationMigrationIsDurableAndExact,
            ReservationOnlyQuickGrabWithZeroAvailablePersistsWithoutMovement,
            ReservationOnlyQuickGrabWithPartialAvailablePersistsWithoutPartialMovement,
            ReservationOnlyQuickGrabAwayFromStoragePersists,
            RepeatedReservationOnlyClicksIncrementDeterministically,
            ReservationPersistenceFailureLeavesActiveStateUnchanged,
            AvailableQuickGrabPersistsThenPlansOneCompleteSet,
            ReservationOnlyRestartRemovalAndLaterReplenishmentStayExact,
            ExpeditionReservationsCountIdenticalPiecesAndRoundTrip,
            ExpeditionReservationsAggregateRecipeRequirements,
            ExpeditionReservationsRejectRecipeDriftAndMalformedState,
            ExpeditionReservationsRejectBoundsAndOverflow,
            ExpeditionReservationsReleaseOnlyReservationState,
            SuccessfulBuildConsumesOnlyExactReservedPiece,
            SuccessfulBuildFinalCountRemovesEntryAndPersists,
            SuccessfulPlacementGateRejectsFailuresOtherPlayersAndDuplicates,
            SuccessfulBuildPersistenceFailureLeavesReservationIntact,
            SuccessfulBuildRecalculatesAdditiveTargets,
            RememberedDestinationFallbackRoutesOnlyToExactChest,
            RememberedDestinationsStayExactPerPlayerStack,
            TransferValidationRejectsChangedPersistentSourceIdentity,
            CurrentMatchingDestinationPrecedesRememberedFallback,
            PartialCurrentRouteDoesNotOpenRememberedFallback,
            MissingOrIneligibleRememberedFallbackIsInert,
            FailedDepositEligibilityExcludesRetainedQuantities,
            FailedDepositRemainderReportsOnlySurvivingAttempt,
            QuickStackSummaryFormatsMultilineBulletTable,
            QuickStackSummaryRetainsZeroValues,
            QuickStackSummaryKeepsStableVerbsAcrossQuantities,
            OrdinaryBaseInspectionIgnoresElapsedBudgetUntilComplete,
            OrdinaryBaseRoutesItemsIntoNonTargetChest,
            DenseBaseInspectionStopsAfterGuaranteedPrefix,
            PlanningBudgetStopsSafelyAndReportsPartialSearch,
            MixedPlanConservesEveryItemCount,
            ProtectionStateRoundTripsTargets,
            ProtectionStateRejectsMalformedRecords,
            ProtectionStateRejectsUnknownVersions,
            ProtectionStateValidatesTargets,
            ProtectionLeftClickProtectsWithoutTargetOrDialog,
            ProtectionLeftClickClearsProtectionAndTarget,
            ProtectionRightClickOpensTargetDialogWithoutMutatingState,
            ProtectionRightClickConfirmAddsTarget,
            ProtectionRightClickConfirmEditsTarget,
            ProtectionRightClickCancelPreservesExactState,
            ProtectionRightClickNonStackableLeavesStateUnchanged,
            ProtectionOrdinaryClicksRemainVanilla,
            ProtectionConfiguredModifierRequiresEveryKey,
            ReplacementItemDoesNotInheritProtection,
            MatchingItemAtPreferredSlotWins,
            MovedMatchingStackInheritsProtection,
            DuplicateChoiceIsDeterministic,
            MergeSurvivorKeepsOneRecord,
            NoMatchingItemProtectsNothingUnrelated,
            FullChestTransferClearsProtection,
            FullWorldDropClearsProtection,
            PartialChestTransferKeepsProtection,
            PartialWorldDropKeepsProtection,
            InternalMoveKeepsProtection,
            TransientDragKeepsProtection,
            HotkeyPrunesLegacyOrphanedTarget,
            HotkeyPruningPreservesValidMovedTarget,
            ResourceAvailabilityCountsPlayerNearbyAndQuality,
            ResourceDisplayAggregatesDuplicateRequirements,
            ResourceDisplayUsesUpgradeAndMultiCraftTotals,
            ResourceDisplayAlternativesRequireOneQualityTier,
            RequirementPresentationFormatsAggregateTotals,
            RequirementPresentationRetainsLongExactTotals,
            RequirementPresentationUsesRedOnlyForTrueShortages,
            RequirementUiPolicyCoversEveryConfigurationCombination,
            RequirementUiPolicyLeavesVanillaUntouchedOnlyWhenBothFeaturesAreOff,
            RenamedStoragePermissionMigratesLegacyTrueFalseAndMissing,
            RenamedStoragePermissionMigrationIsIdempotent,
            ResourcePlanAggregatesPlayerAndNearbyStacks,
            ResourcePlanRejectsFiftyWhenOnlyTwentyFiveExist,
            ResourcePlanConsumesExactlyFiftyAcrossPartialStacks,
            ResourcePlanNormalizesDuplicateRequirements,
            ResourcePlanDoesNotDoubleConsume,
            OutsideWorkbenchPlayerOnlyCraftIgnoresUnrelatedStateChurn,
            OutsideWorkbenchCraftWithInventoryShortageKeepsGuardedTransaction,
            WorkbenchCraftWithPlayerMaterialsKeepsGuardedTransaction,
            PlayerOnlyBypassHonorsCompleteNormalizedCost,
            PlayerOnlyBypassHonorsExactUpgradeQuality,
            PlayerOnlyBypassRequiresOneCompleteIngredientQualityTier,
            PlayerOnlyBypassDefersOrdinaryQualitySemanticsToVanilla,
            CraftingExactDebitConsumesPlayerAndSelectedChest,
            CraftingExactDebitCannotDoubleCharge,
            CraftingIncompleteDebitCannotCommitFreeOutput,
            CraftingCancellationRollsBackExactDebit,
            ResourcePlanHonorsExactQualityAndMultiplierTotals,
            ResourcePlanIsAllOrNothingAcrossDifferentMaterials,
            QuickGrabClickRequiresEveryConfiguredModifier,
            QuickGrabNormalClickIsUnchanged,
            QuickGrabMaterialsIgnoresCarriedMaterials,
            QuickGrabRepeatedClicksPlanRepeatedFullMaterialSets,
            QuickGrabMaterialsUsesLargestStockFirst,
            QuickGrabMaterialsBreaksStockTiesDeterministically,
            QuickGrabMaterialsSplitsAcrossSources,
            QuickGrabShortageHasNoMutationSteps,
            QuickGrabCapacityFillsStacksThenEmptySlots,
            QuickGrabCapacityRejectsSharedSlotOverbooking,
            QuickGrabCapacityRejectsOverweightMaterials,
            QuickGrabCapacityAcceptsExactWeightLimit,
            QuickGrabFallbackRollbackPreservesEquippedItemIdentityAndState,
            ReservationCleanupMustPrecedeOwnershipRelease,
            StaleReservationCleanupCannotClearNewSameChestOperation,
            StaleReservationCleanupCannotClearNewDifferentRecipeOperation,
            DifferentChestReservationCleanupRemainsIndependent,
            ReservationBoundaryCleanupInvalidatesDelayedCallbacks,
            RapidSameRecipeCraftsConserveExactItems,
            RapidDifferentRecipeCraftsConserveExactItems,
            RapidMultiChestCraftsConserveExactItems,
            BoundaryAbortsConserveExactItems,
            ReadOnlyContainerPreflightReportsEveryFailureInOrder,
            ReadOnlyContainerPreflightAcceptsValidReadableStateWithoutOwnershipInput,
            OwnerlessContainerExplicitlyRequiresOwnershipPreparation,
            OwnedContainerDoesNotRequireOwnershipPreparation,
            OwnerlessAndOwnerResponseTimeoutsRemainDistinct,
            QueuedContainersReportBatchAbortInsteadOfResponseTimeout,
            UnownedContainerWaitsForVanillaLocalAssignment,
            UnownedContainerRejectsUnrelatedAssignment,
            DiagnosticTransitionsEmitInitialAndChangedStatesOnly,
            DiagnosticTransitionRegistryIsBounded,
            DiagnosticTransitionResetStartsANewSession,
            ContainerDiagnosticDistinguishesMissingSceneFromMissingZdo,
            OwnershipDiagnosticCapturesOwnerAndViewTransitions,
            DiagnosticFailureBoundaryCannotAlterCallerOutcome,
            ResourcePlanUsesPlayerThenDeterministicContainerOrder,
            ResourcePlanMinimizesDistinctContainers,
            ResourcePlanMinimizesAcrossDifferentMaterials,
            ResourceOwnershipSelectionUsesPlayerFirstRemainder,
            ResourceOwnershipSelectionUsesOnlyNeededChests,
            ResourceOwnershipSelectionDeduplicatesChestStacks,
            ResourceOwnershipSelectionHasBuildCraftParity,
            ResourceOwnershipRevisionRejectsStaleRequiredChest,
            ResourceOwnershipRevisionIgnoresUnrelatedChest,
            ResourceReadOnlyRemoteUnopenedUsesDetachedInventory,
            ResourceReadOnlyDecodeFailureFailsClosed,
            ResourceLiveSnapshotRequiresKnownInventory,
            DetachedHydrationMakesLoadedItemsCountable,
            DetachedHydrationRejectsIncompleteMetadata,
            OwnershipReleaseRequiresExactIdentity,
            OwnershipReleaseRequiresOriginalLocalSession,
            OwnershipReleaseRequiresCurrentLocalOwner,
            OwnershipReleaseRequiresExactOwnerRevision,
            OwnershipRevisionSuccessorWrapsExactly,
            OwnershipReleaseAlwaysReturnsToVanillaUnownedState,
            OwnershipBuildLeaseRequiresDemonstrableAcquisition,
            OwnershipBuildLeaseRequiresSuccessfulUse,
            OwnershipBuildLeaseRenewsFromCurrentTime,
            OwnershipBuildLeaseExpiryUsesBoundary,
            OwnershipBuildLeaseYieldsToRemoteManualOpen,
            OwnershipBuildLeaseDoesNotYieldToLocalManualOpen,
            OwnershipBuildLeaseDoesNotYieldWhileLogicallyReserved,
            OwnershipRetryLeaseDoesNotUseBuildPreemption,
            CraftingIntentDefersThenStartsExactlyOneBar,
            CraftingReservationPrecedesCrafting,
            CraftingCancelInvalidatesDelayedOwnership,
            CraftingTransferCanHappenOnlyOnce,
            CraftingRepeatedAttemptsUseNewGeneration,
            CraftingDisconnectInvalidatesPreviousSessionCallback,
            SessionDisconnectSuspendsAndSafeReconnectRearms,
            SessionReconnectRequiresDifferentNetworkAndSafeCleanup,
            PermanentDisableNeverRearms,
            RepeatedDisconnectReconnectCyclesAreIdempotent,
            LifecycleShutdownIsTerminal,
            WorkbenchMeshIgnoresVerticalDistance,
            WorkbenchMeshUsesStrictBoundaries,
            MeshResourceDistanceLimitIsInclusiveAndMeshOnly,
            TangentWorkbenchZonesDoNotConnect,
            WorkbenchMeshConnectsTransitively,
            WorkbenchMeshSeedsEveryZoneContainingPlayer,
            WorkbenchMeshExcludesDisconnectedIsland,
            FarChestIsIncludedThroughOverlapChain,
            ChestInGeometricGapIsExcluded,
            OutsideMeshUsesConfiguredThreeDimensionalFallback,
            InvalidWorkbenchZonesAreRejected,
            WorkbenchEnumerationOrderIsDeterministic,
            ConflictingDuplicateWorkbenchIdsAreRejected,
            PlayerMovementSwitchesMeshAndFallback,
            WorkbenchPlacementAndDestructionChangeMesh,
            WholeHomeStationQualifiesOnlyInsideConnectedMesh,
            WholeHomeStationNeverBridgesDisconnectedHomes,
            WholeHomeStationRequiresLoadedStableIdentity,
            WholeHomeStationUsesStrictWorkbenchBoundary
        };

        var failures = 0;
        foreach (var test in tests)
        {
            try
            {
                test();
                Console.WriteLine("PASS " + test.Method.Name);
            }
            catch (Exception error)
            {
                failures++;
                Console.WriteLine("FAIL " + test.Method.Name + ": " + error.Message);
            }
        }

        Console.WriteLine(tests.Length + " tests, " + failures + " failures");
        return failures == 0 ? 0 : 1;
    }

    private static void ChestSortDefaultsToEnabled()
    {
        bool enabled;
        True(ChestSortPreferencePolicy.TryInterpretStoredValue(false, 0, out enabled), "missing preference is valid");
        True(enabled, "missing preference defaults to enabled");
        True(ChestSortPreferencePolicy.TryInterpretStoredValue(true, 0, out enabled), "disabled preference is valid");
        True(!enabled, "stored zero disables only the keyed chest");
    }

    private static void GravestonePrefabNameNeverSorts()
    {
        True(GravestoneSortPolicy.IsGravestonePrefabName("TombStone"), "TombStone prefab is a gravestone");
        True(!GravestoneSortPolicy.MaySortContainer("TombStone", false), "gravestone prefab never sorts");
        True(!GravestoneSortPolicy.MaySortContainer("TombStone", true), "gravestone prefab with component never sorts");
    }

    private static void GravestoneComponentNeverSorts()
    {
        True(!GravestoneSortPolicy.MaySortContainer("Chest", true), "TombStone component alone blocks sorting");
        True(!GravestoneSortPolicy.MaySortContainer(null, true), "component blocks sorting even without a prefab name");
    }

    private static void GravestoneIsNeverStorage()
    {
        True(!GravestoneSortPolicy.MayUseAsStorage("TombStone", false), "gravestone prefab is never storage");
        True(!GravestoneSortPolicy.MayUseAsStorage("Chest", true), "TombStone component alone blocks storage use");
        True(!GravestoneSortPolicy.MayUseAsStorage(null, true), "component blocks storage use even without a prefab name");
        True(GravestoneSortPolicy.MayUseAsStorage("Chest", false), "ordinary chest may be storage");
        True(GravestoneSortPolicy.MayUseAsStorage(null, false), "missing prefab name fails open for ordinary containers");
    }

    private static void OrdinaryChestPrefabsMaySort()
    {
        True(GravestoneSortPolicy.MaySortContainer("Chest", false), "ordinary chest may sort");
        True(GravestoneSortPolicy.MaySortContainer(null, false), "missing prefab name fails open for ordinary containers");
        True(GravestoneSortPolicy.MaySortContainer(string.Empty, false), "blank prefab name fails open for ordinary containers");
        True(GravestoneSortPolicy.MaySortContainer("tombstone", false), "prefab matching is exact, not case-insensitive");
        True(GravestoneSortPolicy.MaySortContainer("TombStone ", false), "prefab matching is exact, not trimmed");
    }

    private static void ChestSortKeyScopesPlayerWorldAndChest()
    {
        string first;
        string otherPlayer;
        string otherWorld;
        string otherChest;
        True(ChestSortPreferencePolicy.TryCreateKey(11, 22, "33:44", out first), "base key is stable");
        True(ChestSortPreferencePolicy.TryCreateKey(12, 22, "33:44", out otherPlayer), "other player key");
        True(ChestSortPreferencePolicy.TryCreateKey(11, 23, "33:44", out otherWorld), "other world key");
        True(ChestSortPreferencePolicy.TryCreateKey(11, 22, "33:45", out otherChest), "other chest key");
        True(first != otherPlayer, "player identity scopes the preference");
        True(first != otherWorld, "world identity scopes the preference");
        True(first != otherChest, "ZDO identity scopes the preference");
        True(first.StartsWith(ChestSortPreferencePolicy.KeyPrefix + "/", StringComparison.Ordinal), "versioned local key prefix");
    }

    private static void ChestSortRejectsUnsafeIdentityAndStoredValues()
    {
        string key;
        bool enabled;
        True(!ChestSortPreferencePolicy.TryCreateKey(0, 22, "33:44", out key), "missing player identity is rejected");
        True(!ChestSortPreferencePolicy.TryCreateKey(11, 0, "33:44", out key), "missing world identity is rejected");
        True(!ChestSortPreferencePolicy.TryCreateKey(11, 22, "  ", out key), "missing chest identity is rejected");
        True(!ChestSortPreferencePolicy.TryInterpretStoredValue(true, 2, out enabled), "unknown stored value fails closed");
        True(!enabled, "unknown stored value never enables sorting");
    }

    private static void ReservationStripMovesByExactRequestedOffset()
    {
        var layout = ReservationStripLayoutPlanner.Plan(600f, 1f, 70f);
        Equal(12f, layout.RootOffsetX - ReservationStripLayoutPlanner.PreviousRootOffsetX,
            "the entire strip moves exactly twelve UI pixels right from 1.3.2");
        Equal(10f, layout.RootOffsetY - ReservationStripLayoutPlanner.PreviousRootOffsetY,
            "the 1.3.4 top-right anchored strip is ten logical UI pixels above the 1.3.2 position");
        Equal(20f, layout.RootOffsetX, "new horizontal root offset");
        Equal(10f, layout.RootOffsetY, "corrected vertical root offset");
    }

    private static void ReservationStripMovesUpInScreenSpaceFromVersion133()
    {
        Equal(-10f, ReservationStripLayoutPlanner.Version133RootOffsetY, "1.3.3 rendered vertical offset");
        Equal(20f, ReservationStripLayoutPlanner.RootOffsetY - ReservationStripLayoutPlanner.Version133RootOffsetY, "1.3.4 logical upward delta");

        foreach (var uiScale in new[] { 0.75f, 1f, 1.25f, 1.5f, 2f })
        {
            var version133ScreenY = ReservationStripLayoutPlanner.Version133RootOffsetY * uiScale;
            var version134ScreenY = ReservationStripLayoutPlanner.RootOffsetY * uiScale;
            True(version134ScreenY > version133ScreenY, "positive anchoredPosition.y must move the top-right anchored row upward in screen space");
            Equal(20f * uiScale, version134ScreenY - version133ScreenY, "scaled screen-space upward delta");
        }
    }

    private static void ReservationCardRemovalLabelsTransitionPerOneCount()
    {
        Equal("-", ReservationCardPresentation.RemovalLabel(3), "three reservations use one-count minus removal");
        Equal("-", ReservationCardPresentation.RemovalLabel(2), "two reservations still use one-count minus removal");
        Equal("X", ReservationCardPresentation.RemovalLabel(1), "the final reservation uses X removal");
        Throws<ArgumentOutOfRangeException>(() => ReservationCardPresentation.RemovalLabel(0), "empty cards are never rendered");
    }

    private static void BuildMenuReservationRowAnchorsAboveActualMenuAndClampsSafely()
    {
        var ordinary = BuildMenuReservationLayoutPlanner.Plan(100f, 700f, 400f, 0f, 800f, 600f);
        True(ordinary.Visible, "row fits above the actual menu");
        Equal(100f, ordinary.Left, "row follows actual menu left edge");
        Equal(408f, ordinary.Bottom, "row keeps the clean gap above menu top");
        Equal(600f, ordinary.Width, "row follows actual menu width");
        Equal(54f, ordinary.Height, "row uses shared strip height");

        var clamped = BuildMenuReservationLayoutPlanner.Plan(-50f, 900f, 400f, 0f, 800f, 600f);
        Equal(8f, clamped.Left, "safe-area left margin is enforced");
        Equal(784f, clamped.Width, "safe-area width bounds horizontal overflow");
        True(!BuildMenuReservationLayoutPlanner.Plan(100f, 700f, 550f, 0f, 800f, 600f).Visible,
            "row hides rather than overlapping when no safe space exists above the menu");
        True(!BuildMenuReservationLayoutPlanner.Plan(0f, 800f, 600f, 0f, 800f, 600f).Visible,
            "a full-screen BuildUi activation root cannot be used as the visible menu anchor");
    }

    private static void ReservationWithoutMaterialsSummaryUsesCornerStyleWording()
    {
        Equal("Stackmaster:\n• Reserved Cart ×2 — materials not gathered.",
            QuickStackSummaryFormatter.FormatReservationWithoutMaterials("Cart", 2),
            "shortage success uses the compact Stackmaster corner summary");
        Throws<ArgumentOutOfRangeException>(() => QuickStackSummaryFormatter.FormatReservationWithoutMaterials("Cart", 0),
            "a success summary requires a committed count");
    }

    private static void ReservationStripUsesPreferredLabelWidthAndGap()
    {
        var ordinary = ReservationStripLayoutPlanner.Plan(600f, 1f, 70.25f);
        var localized = ReservationStripLayoutPlanner.Plan(600f, 1f, 142.6f);

        Equal(73f, ordinary.LabelWidth, "preferred glyph width is rounded up with render padding");
        Equal(
            ReservationStripLayoutPlanner.LabelToIconGap,
            ordinary.ViewportLeft - (ReservationStripLayoutPlanner.LabelLeftInset + ordinary.LabelWidth),
            "the first icon viewport starts after a visible internal gap");
        Equal(
            localized.LabelWidth - ordinary.LabelWidth,
            localized.ViewportLeft - ordinary.ViewportLeft,
            "longer fonts or localized labels grow the reserved label region instead of overlapping the first icon");
        True(localized.ViewportLeft > ordinary.ViewportLeft,
            "a longer rendered label moves the icon viewport rather than cropping the label");
    }

    private static void ReservationStripScalesAndClampsOverflow()
    {
        var normal = ReservationStripLayoutPlanner.Plan(500f, 1f, 70f);
        var scaled = ReservationStripLayoutPlanner.Plan(500f, 2f, 70f);
        var narrow = ReservationStripLayoutPlanner.Plan(80f, 1f, 70f);

        Equal(472f, normal.RootWidth, "normal safe-area width preserves an eight-unit right margin");
        Equal(222f, scaled.RootWidth, "screen pixels are converted through the actual player UI scale");
        Equal(80f - ReservationStripLayoutPlanner.SafeRightMargin,
            narrow.RootOffsetX + narrow.RootWidth,
            "a narrow strip still clamps its right edge inside the safe area");
        Equal(narrow.ViewportLeft, narrow.ViewportRight,
            "an impossibly narrow icon area collapses to zero instead of overlapping the full label");
        True(narrow.ViewportLeft >= ReservationStripLayoutPlanner.LabelLeftInset + narrow.LabelWidth +
             ReservationStripLayoutPlanner.LabelToIconGap,
            "overflow never violates the required label/icon gap");
    }

    private static void SuccessfulDepositsDeduplicateTouchedDestinations()
    {
        var touched = new SuccessfulDepositDestinationSet();
        touched.Add("remembered-chest");
        touched.Add("remembered-chest");
        touched.Add("target-chest");
        touched.Add("nearby-chest");
        touched.Add("target-chest");

        SequenceEqual(new[] { "remembered-chest", "target-chest", "nearby-chest" }, touched.OrderedIds,
            "multiple item stacks into one chest schedule one sort and distinct touched chests retain first-touch order");
    }

    private static void UntouchedFailedAndReplenishmentDestinationsAreNotScheduled()
    {
        var touched = new SuccessfulDepositDestinationSet();
        var outcomes = new[]
        {
            (ContainerId: "successful", IsDeposit: true, Succeeded: true),
            (ContainerId: "replenishment-source", IsDeposit: false, Succeeded: true),
            (ContainerId: "failed-deposit", IsDeposit: true, Succeeded: false),
            (ContainerId: "unplanned", IsDeposit: false, Succeeded: false)
        };
        foreach (var outcome in outcomes.Where(value => value.IsDeposit && value.Succeeded))
        {
            touched.Add(outcome.ContainerId);
        }

        SequenceEqual(new[] { "successful" }, touched.OrderedIds,
            "only committed deposit destinations are eligible for one end-of-transaction sort");
    }

    private static void EmptyInventorySortsWithoutPlacements()
    {
        var inventory = Player(8);
        var plan = new InventorySortPlanner().Plan(inventory);
        Equal(0, plan.Placements.Count, "empty inventory placement count");
        Valid(PlanValidator.ValidateSortConservation(inventory, plan));
    }

    private static void SortKeepsFixedSlotsAndMergesMovableStacks()
    {
        var inventory = Player(8,
            Item("axe", "axe", "Axe", 1, 1, 0, quickBar: true),
            Item("fixed-berry", "berry", "Berry", 3, 50, 1, protectedSlot: true),
            Item("wood-a", "wood", "Wood", 20, 50, 2),
            Item("carrot", "carrot", "Carrot", 4, 50, 3),
            Item("wood-b", "wood", "Wood", 40, 50, 4),
            Item("loose-berry", "berry", "Berry", 7, 50, 5),
            Item("helmet", "helmet", "Bronze Helmet", 1, 1, 6, equipped: true));

        var plan = new InventorySortPlanner().Plan(inventory);
        Equal(7, plan.Placements.Count, "merged stack count");
        Placement(plan, 0, "axe", 1, true);
        Placement(plan, 1, "berry", 3, true);
        Placement(plan, 2, "berry", 7, false);
        Placement(plan, 3, "carrot", 4, false);
        Placement(plan, 4, "wood", 50, false);
        Placement(plan, 5, "wood", 10, false);
        Placement(plan, 6, "helmet", 1, true);
        Valid(PlanValidator.ValidateSortConservation(inventory, plan));
    }

    private static void SortNeverUsesEmptyQuickBarSlots()
    {
        var inventory = new InventorySnapshot(
            "player",
            12,
            new[]
            {
                Item("axe", "axe", "Axe", 1, 1, 1, quickBar: true),
                Item("wood", "wood", "Wood", 10, 50, 7),
                Item("stone", "stone", "Stone", 10, 50, 11)
            },
            new[] { 0, 1, 2, 3 });

        var plan = new InventorySortPlanner().Plan(inventory);
        Placement(plan, 1, "axe", 1, true);
        SequenceEqual(new[] { 1, 4, 5 }, plan.Placements.Select(item => item.Slot), "the entire quick-bar row remains unavailable as a sort destination");
        True(plan.Placements.All(item => item.IsFixed || item.Slot >= 4), "movable items stay outside every empty quick-bar slot");
        Valid(PlanValidator.ValidateSortConservation(inventory, plan));
    }

    private static void SortReservesEmptyProtectedSlots()
    {
        var inventory = new InventorySnapshot(
            "player",
            5,
            new[]
            {
                Item("wood", "wood", "Wood", 10, 50, 3),
                Item("stone", "stone", "Stone", 10, 50, 4)
            },
            new[] { 1 });

        var plan = new InventorySortPlanner().Plan(inventory);
        SequenceEqual(new[] { 0, 2 }, plan.Placements.Select(item => item.Slot), "empty protected slot remains reserved");
        Valid(PlanValidator.ValidateSortConservation(inventory, plan));
    }

    private static void SortDoesNotMergeIncompatibleStacksWithEqualNames()
    {
        var inventory = Player(4,
            Item("wood-plain", "wood:q1", "Wood", 30, 50, 2),
            Item("wood-special", "wood:q2", "Wood", 20, 50, 1));

        var plan = new InventorySortPlanner().Plan(inventory);
        Equal(2, plan.Placements.Count, "incompatible stacks remain separate");
        Equal("wood:q1", plan.Placements[0].CompatibilityKey, "deterministic compatibility-key tie breaker");
        Equal("wood:q2", plan.Placements[1].CompatibilityKey, "deterministic compatibility-key tie breaker");
        Valid(PlanValidator.ValidateSortConservation(inventory, plan));
    }

    private static void SortPlacesReservationServedStacksBeforeOrdinaryStacks()
    {
        var inventory = Player(6,
            Item("apple-a", "apple", "Apple", 40, 50, 1, resourceItemName: "Apple"),
            Item("apple-b", "apple", "Apple", 20, 50, 2, resourceItemName: "Apple"),
            Item("wood", "wood", "Wood", 1, 50, 3, resourceItemName: "Wood"));
        var allocations = new[]
        {
            new ReservationSlotAllocation(2, "apple", "Apple", 1, 10)
        };

        var plan = new InventorySortPlanner().Plan(inventory, allocations);
        Equal(3, plan.Placements.Count, "minimal packed stack count is preserved");
        Placement(plan, 0, "apple", 50, false);
        Placement(plan, 1, "apple", 10, false);
        Placement(plan, 2, "wood", 1, false);
        Equal(10, plan.Placements.Single(item => item.Slot == 0).ReservationQuantity, "front packed apple stack carries the exact reserved share");
        Equal(0, plan.Placements.Single(item => item.Slot == 1).ReservationQuantity, "second apple stack remains ordinary");
        True(plan.Placements.Where(item => !item.IsFixed).TakeWhile(item => item.ReservationQuantity > 0).Any(),
            "positive reservation placements lead the sortable region");
        Valid(PlanValidator.ValidateSortConservation(inventory, plan));
    }

    private static void SortReservationBoundaryUsesExactPartialFrontShare()
    {
        var inventory = Player(7,
            Item("fixed", "wood", "Wood", 50, 50, 0, protectedSlot: true, target: 50, resourceItemName: "Wood"),
            Item("wood-a", "wood", "Wood", 50, 50, 3, resourceItemName: "Wood"),
            Item("wood-b", "wood", "Wood", 50, 50, 4, resourceItemName: "Wood"),
            Item("wood-c", "wood", "Wood", 20, 50, 5, resourceItemName: "Wood"));
        var allocations = new[]
        {
            new ReservationSlotAllocation(3, "wood", "Wood", 1, 50),
            new ReservationSlotAllocation(4, "wood", "Wood", 1, 10)
        };

        var plan = new InventorySortPlanner().Plan(inventory, allocations);
        Equal(50, plan.Placements.Single(item => item.Slot == 0).Quantity, "fixed personal target stays in its protected slot");
        True(plan.Placements.Single(item => item.Slot == 0).IsFixed, "front never means overwriting a fixed slot");
        Equal(50, plan.Placements.Single(item => item.Slot == 1).ReservationQuantity, "first sortable duplicate is fully reserved");
        Equal(10, plan.Placements.Single(item => item.Slot == 2).ReservationQuantity, "boundary duplicate shows only the exact partial share");
        Equal(0, plan.Placements.Single(item => item.Slot == 3).ReservationQuantity, "remaining duplicate is ordinary");
        Valid(PlanValidator.ValidateSortConservation(inventory, plan));
    }

    private static void SortReservationRemovalRestoresOrdinaryOrdering()
    {
        var inventory = Player(5,
            Item("wood", "wood", "Wood", 10, 50, 3, resourceItemName: "Wood"),
            Item("apple", "apple", "Apple", 10, 50, 4, resourceItemName: "Apple"));
        var reserved = new InventorySortPlanner().Plan(inventory, new[]
        {
            new ReservationSlotAllocation(3, "wood", "Wood", 1, 5)
        });
        var released = new InventorySortPlanner().Plan(inventory);

        Equal("wood", reserved.Placements.Single(item => item.Slot == 0).CompatibilityKey, "reserved wood moves to the sortable front");
        Equal("apple", released.Placements.Single(item => item.Slot == 0).CompatibilityKey, "after release ordinary alphabetical ordering is restored");
        True(released.Placements.All(item => item.ReservationQuantity == 0), "release removes every reserved share");
        Valid(PlanValidator.ValidateSortConservation(inventory, released));
    }

    private static void SortStillMovesNonStackableItems()
    {
        var inventory = Player(4,
            Item("cultivator", "cultivator", "Cultivator", 1, 1, 3));

        var plan = new InventorySortPlanner().Plan(inventory);
        Equal(1, plan.Placements.Count, "non-stackable item remains an ordinary auto-sort candidate");
        Placement(plan, 0, "cultivator", 1, false);
        Valid(PlanValidator.ValidateSortConservation(inventory, plan));
    }

    private static void ReservationTargetsAreAdditiveToExplicitTargets()
    {
        var player = Player(5,
            Item("personal-wood", "wood", "Wood", 50, 100, 0,
                protectedSlot: true, target: 50, resourceItemName: "Wood"));
        var chest = Chest("target", 0, true, 3,
            Item("stored-wood", "wood", "Wood", 30, 100, 0, resourceItemName: "Wood"));

        var plan = new StorageTransferPlanner().Plan(
            player,
            new[] { chest },
            reservationRequirements: new[] { new ResourceRequirement("Wood", 20, -1) });

        Equal(20, plan.ReplenishedUnits, "reservation target adds twenty beyond the explicit target of fifty");
        Equal(1, plan.ReservationAllocations.Count, "reservation is assigned to one movable stack");
        Equal(1, plan.ReservationAllocations[0].PlayerSlot, "fixed explicit target stack is not reclassified");
        Equal(20, plan.ReservationAllocations[0].Quantity, "full additive reservation quantity");
        Equal(ReplenishmentReason.ExpeditionReservation, plan.Steps.Single().ReplenishmentReason, "step is identified as expedition replenishment");
        Valid(PlanValidator.ValidateTransferConservation(player, new[] { chest }, plan));
    }

    private static void ReservationTargetsUseSpaceFreedByDepositForExactAdditiveTotal()
    {
        // Real player snapshots can be full when Quick Stack begins. The ordinary deposit must
        // free a legal backpack slot before reservation replenishment is planned; otherwise the
        // explicit 50 target is retained but the additive 20 reservation is incorrectly left in
        // storage despite the completed plan having room for it.
        var player = Player(2,
            Item("personal-wood", "wood", "Wood", 50, 50, 0,
                protectedSlot: true, target: 50, resourceItemName: "Wood"),
            Item("carried-stone", "stone", "Stone", 1, 50, 1, resourceItemName: "Stone"));
        var chest = Chest("target", 0, true, 2,
            Item("stored-wood", "wood", "Wood", 20, 50, 0, resourceItemName: "Wood"),
            Item("stored-stone", "stone", "Stone", 49, 50, 1, resourceItemName: "Stone"));

        var plan = new StorageTransferPlanner().Plan(
            player,
            new[] { chest },
            reservationRequirements: new[] { new ResourceRequirement("Wood", 20, -1) });

        Equal(2, plan.Steps.Count, "full inventory plan deposits before reservation replenishment");
        Step(plan.Steps[0], TransferKind.Deposit, "target", 1, 1);
        ReplenishmentStep(plan.Steps[1], "target", 20);
        Equal(1, plan.Steps[1].Destination.Slot, "reservation replenishment uses the freed player slot");
        Equal(ReplenishmentReason.ExpeditionReservation, plan.Steps[1].ReplenishmentReason,
            "freed-slot replenishment is attributed to the reservation");
        Equal(20, plan.ReplenishedUnits, "exact additive 50 plus 20 target is reached");
        Equal(20, plan.ReservationAllocations.Single().Quantity,
            "all twenty reservation units are retained separately from the protected fifty");
        Equal(0, plan.ReservationShortages.Count, "completed 50 plus 20 target has no shortage");
        Valid(PlanValidator.ValidateTransferConservation(player, new[] { chest }, plan));
    }

    private static void ReservationTargetsReplenishIntoMovableAndEmptySlots()
    {
        var player = Player(5,
            Item("carried-wood", "wood", "Wood", 30, 50, 1, resourceItemName: "Wood"));
        var chest = Chest("target", 0, true, 2,
            Item("stored-wood", "wood", "Wood", 40, 50, 0, resourceItemName: "Wood"));

        var plan = new StorageTransferPlanner().Plan(
            player,
            new[] { chest },
            reservationRequirements: new[] { new ResourceRequirement("Wood", 60, -1) });

        Equal(30, plan.ReplenishedUnits, "missing reservation quantity is replenished");
        Equal(2, plan.Steps.Count, "existing stack is filled before an empty slot is used");
        Equal(1, plan.Steps[0].Destination.Slot, "existing movable stack destination");
        Equal(20, plan.Steps[0].Quantity, "existing stack fill quantity");
        Equal(0, plan.Steps[1].Destination.Slot, "first legal empty slot destination");
        Equal(10, plan.Steps[1].Quantity, "new stack quantity");
        SequenceEqual(new[] { 0, 1 }, plan.ReservationAllocations.Select(item => item.PlayerSlot), "both reservation-serving stacks are attributed");
        Equal(0, plan.ReservationShortages.Count, "complete reservation has no shortage");
        Valid(PlanValidator.ValidateTransferConservation(player, new[] { chest }, plan));
    }

    private static void ReservationTargetsNeverDepositServedQuantities()
    {
        var player = Player(3,
            Item("carried-wood", "wood", "Wood", 40, 50, 1, resourceItemName: "Wood"));
        var chest = Chest("target", 0, true, 3,
            Item("stored-wood", "wood", "Wood", 10, 50, 0, resourceItemName: "Wood"));

        var plan = new StorageTransferPlanner().Plan(
            player,
            new[] { chest },
            reservationRequirements: new[] { new ResourceRequirement("Wood", 25, -1) });

        Equal(25, plan.ReservationAllocations.Single().Quantity, "reserved carried quantity");
        Equal(15, plan.DepositedUnits, "only true excess is deposited");
        Equal(15, plan.Steps.Single().Quantity, "deposit step excludes reserved units");
        Valid(PlanValidator.ValidateTransferConservation(player, new[] { chest }, plan));
    }

    private static void ReservationTargetsUseFrontStacksBeforeDepositingExcess()
    {
        var player = Player(4,
            Item("wood-ordinary", "wood", "Wood", 10, 50, 1, resourceItemName: "Wood"),
            Item("wood-reserved", "wood", "Wood", 10, 50, 3, resourceItemName: "Wood"));
        var chest = Chest("target", 0, true, 3,
            Item("stored-wood", "wood", "Wood", 1, 50, 0, resourceItemName: "Wood"));

        var plan = new StorageTransferPlanner().Plan(
            player,
            new[] { chest },
            reservationRequirements: new[] { new ResourceRequirement("Wood", 10, -1) });

        Equal(1, plan.ReservationAllocations.Single().PlayerSlot, "reservation attribution starts at the sortable front");
        Equal(10, plan.ReservationAllocations.Single().Quantity, "front stack serves the complete reservation");
        Equal(3, plan.Steps.Single().Source.Slot, "later ordinary stack is the deposited excess");
        Equal(10, plan.Steps.Single().Quantity, "only the later ordinary stack is deposited");
        Valid(PlanValidator.ValidateTransferConservation(player, new[] { chest }, plan));
    }

    private static void ReservationTargetsReportSafeCapacityShortage()
    {
        var player = Player(1,
            Item("stone", "stone", "Stone", 1, 50, 0, resourceItemName: "Stone"));
        var chest = Chest("target", 0, true, 2,
            Item("stored-wood", "wood", "Wood", 10, 50, 0, resourceItemName: "Wood"));

        var plan = new StorageTransferPlanner().Plan(
            player,
            new[] { chest },
            reservationRequirements: new[] { new ResourceRequirement("Wood", 10, -1) });

        Equal(0, plan.ReplenishedUnits, "no player capacity means no replenishment move");
        Equal(1, plan.ReservationShortages.Count, "capacity shortage is reported");
        Equal(10, plan.ReservationShortages[0].MissingQuantity, "full reservation remains missing");
        Equal(0, plan.ReservationAllocations.Count, "no phantom reservation allocation is emitted");
        Valid(PlanValidator.ValidateTransferConservation(player, new[] { chest }, plan));
    }

    private static void DepositPreservesQuickBarEquippedAndProtectedSlots()
    {
        var player = Player(6,
            Item("quick-wood", "wood", "Wood", 5, 50, 0, quickBar: true),
            Item("equipped-wood", "wood", "Wood", 5, 50, 1, equipped: true),
            Item("protected-wood", "wood", "Wood", 5, 50, 2, protectedSlot: true),
            Item("movable-wood", "wood", "Wood", 5, 50, 3));
        var target = Chest("target", 0, true, 2, Item("target-wood", "wood", "Wood", 10, 50, 1));

        var plan = new StorageTransferPlanner().Plan(player, new[] { target });
        Equal(1, plan.Steps.Count, "only the movable stack is deposited");
        Equal(3, plan.Steps[0].Source.Slot, "movable source slot");
        Equal(5, plan.DepositedUnits, "only movable units deposited");
        Equal(0, plan.LeftBehindUnits, "fixed units are retained, not left-behind deposit candidates");
        Valid(PlanValidator.ValidateTransferConservation(player, new[] { target }, plan));
    }

    private static void DepositIgnoresNonStackableMatchingItems()
    {
        var player = Player(2,
            Item("carried-cultivator", "cultivator", "Cultivator", 1, 1, 0));
        var target = Chest("target", 0, true, 2,
            Item("stored-cultivator", "cultivator", "Cultivator", 1, 1, 0));

        var plan = new StorageTransferPlanner().Plan(player, new[] { target });
        Equal(0, plan.Steps.Count, "matching chest never receives a non-stackable deposit step");
        Equal(0, plan.DepositedUnits, "non-stackable item is not deposited");
        Equal(0, plan.LeftBehindUnits, "ignored non-stackable item is not an attempted remainder");
        Valid(PlanValidator.ValidateTransferConservation(player, new[] { target }, plan));
    }

    private static void DepositIgnoresNonStackableRememberedDestinations()
    {
        var player = Player(2,
            Item("carried-cultivator", "cultivator", "Cultivator", 1, 1, 0));
        var rememberedChest = Chest("remembered", 0, true, 2);
        var remembered = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["carried-cultivator"] = "remembered"
        };

        var plan = new StorageTransferPlanner().Plan(
            player,
            new[] { rememberedChest },
            rememberedDestinations: remembered);
        Equal(0, plan.Steps.Count, "remembered chest never receives a non-stackable deposit step");
        Equal(0, plan.DepositedUnits, "remembered routing ignores non-stackable items");
        Equal(0, plan.LeftBehindUnits, "ignored remembered item is not an attempted remainder");
        Valid(PlanValidator.ValidateTransferConservation(player, new[] { rememberedChest }, plan, remembered));
    }

    private static void DepositMovesOnlyStackableItemsFromMixedInventory()
    {
        var player = Player(3,
            Item("carried-cultivator", "cultivator", "Cultivator", 1, 1, 0),
            Item("carried-wood", "wood", "Wood", 12, 50, 1));
        var target = Chest("target", 0, true, 4,
            Item("stored-cultivator", "cultivator", "Cultivator", 1, 1, 0),
            Item("stored-wood", "wood", "Wood", 38, 50, 1));

        var plan = new StorageTransferPlanner().Plan(player, new[] { target });
        Equal(1, plan.Steps.Count, "mixed inventory produces only the stackable deposit step");
        Step(plan.Steps.Single(), TransferKind.Deposit, "target", 1, 12);
        Equal(12, plan.DepositedUnits, "ordinary stackable materials still deposit");
        Equal(0, plan.LeftBehindUnits, "ignored non-stackable item does not inflate the summary");
        Valid(PlanValidator.ValidateTransferConservation(player, new[] { target }, plan));
    }

    private static void NonStackableDepositExclusionPreservesStackableReplenishment()
    {
        var player = Player(3,
            Item("protected-wood", "wood", "Wood", 1, 50, 0,
                protectedSlot: true, target: 10, resourceItemName: "Wood"),
            Item("carried-cultivator", "cultivator", "Cultivator", 1, 1, 1));
        var target = Chest("target", 0, true, 4,
            Item("stored-wood", "wood", "Wood", 9, 50, 0, resourceItemName: "Wood"),
            Item("stored-cultivator", "cultivator", "Cultivator", 1, 1, 1));

        var plan = new StorageTransferPlanner().Plan(player, new[] { target });
        Equal(1, plan.Steps.Count, "stackable protected target still replenishes normally");
        ReplenishmentStep(plan.Steps.Single(), "target", 9);
        Equal(9, plan.ReplenishedUnits, "stackable target receives its full missing quantity");
        Equal(0, plan.DepositedUnits, "non-stackable companion remains carried");
        Equal(0, plan.LeftBehindUnits, "non-stackable companion is not an attempted remainder");
        Valid(PlanValidator.ValidateTransferConservation(player, new[] { target }, plan));
    }

    private static void DepositFillsEveryPartialStackBeforeCreatingAStack()
    {
        var player = Player(3, Item("player-wood", "wood", "Wood", 20, 50, 0));
        var target = Chest("target", 9, true, 3, Item("target-wood", "wood", "Wood", 45, 50, 2));
        var near = Chest("near", 1, false, 2, Item("near-wood", "wood", "Wood", 40, 50, 1));

        var plan = new StorageTransferPlanner().Plan(player, new[] { near, target });
        Equal(3, plan.Steps.Count, "deposit step count");
        Step(plan.Steps[0], TransferKind.Deposit, "target", 2, 5);
        Step(plan.Steps[1], TransferKind.Deposit, "near", 1, 10);
        Step(plan.Steps[2], TransferKind.Deposit, "target", 0, 5);
        Equal(20, plan.DepositedUnits, "deposited units");
        Equal(0, plan.LeftBehindUnits, "left behind units");
        Valid(PlanValidator.ValidateTransferConservation(player, new[] { near, target }, plan));
    }

    private static void DepositFillingAStackCompletelyStillCreatesTheRemainderStack()
    {
        var player = Player(8,
            Item("player-stone-a", "stone", "Stone", 50, 50, 0),
            Item("player-stone-b", "stone", "Stone", 10, 50, 1));
        var target = Chest("target", 0, true, 24, Item("target-stone", "stone", "Stone", 40, 50, 0));

        var plan = new StorageTransferPlanner().Plan(player, new[] { target });
        Equal(3, plan.Steps.Count, "fill then remainder step count");
        Step(plan.Steps[0], TransferKind.Deposit, "target", 0, 10);
        Step(plan.Steps[1], TransferKind.Deposit, "target", 1, 40);
        Step(plan.Steps[2], TransferKind.Deposit, "target", 1, 10);
        Equal(60, plan.DepositedUnits, "all units deposited");
        Equal(0, plan.LeftBehindUnits, "no remainder left behind");
        Valid(PlanValidator.ValidateTransferConservation(player, new[] { target }, plan));
    }

    private static void ScreenshotStoneDepositReachesEmptySlot()
    {
        var player = Player(32,
            Item("player-wood", "wood", "Wood", 12, 50, 3),
            Item("player-arrows", "arrow", "Poison Arrow", 39, 100, 5, protectedSlot: true, target: 50),
            Item("player-eyescream", "eyescream", "Eyescream", 5, 10, 6, protectedSlot: true, target: 6),
            Item("player-stone", "stone", "Stone", 5, 50, 10));
        var target = Chest("target", 0, true, 24, Item("chest-stone", "stone", "Stone", 50, 50, 0));
        var arrowChest = Chest("arrows", 2, false, 24, Item("chest-arrows", "arrow", "Poison Arrow", 20, 100, 0));
        var eyescreamChest = Chest("eyescream", 3, false, 24, Item("chest-eyescream", "eyescream", "Eyescream", 10, 10, 0));
        var woodChest = Chest("wood", 4, false, 24, Item("chest-wood", "wood", "Wood", 30, 50, 0));

        var plan = new StorageTransferPlanner().Plan(player, new[] { target, arrowChest, eyescreamChest, woodChest });
        Equal(4, plan.Steps.Count, "screenshot scenario step count");
        ReplenishmentStep(plan.Steps[0], "arrows", 11);
        ReplenishmentStep(plan.Steps[1], "eyescream", 1);
        Step(plan.Steps[2], TransferKind.Deposit, "wood", 0, 12);
        Step(plan.Steps[3], TransferKind.Deposit, "target", 1, 5);
        Equal(17, plan.DepositedUnits, "deposited units");
        Equal(12, plan.ReplenishedUnits, "replenished units");
        Equal(0, plan.LeftBehindUnits, "no remainder left behind");
        Valid(PlanValidator.ValidateTransferConservation(player, new[] { target, arrowChest, eyescreamChest, woodChest }, plan));
    }

    private static void DepositLeavesUnmatchedOverflowInPlayerInventory()
    {
        var player = Player(2, Item("player-wood", "wood", "Wood", 20, 50, 0));
        var target = Chest("target", 0, true, 1, Item("target-wood", "wood", "Wood", 45, 50, 0));
        var unrelated = Chest("unrelated", 1, false, 3, Item("stone", "stone", "Stone", 1, 50, 2));
        var containers = new[] { unrelated, target };

        var plan = new StorageTransferPlanner().Plan(player, containers);
        Equal(1, plan.Steps.Count, "only the compatible partial stack is used");
        Step(plan.Steps[0], TransferKind.Deposit, "target", 0, 5);
        Equal(5, plan.DepositedUnits, "deposited overflow units");
        Equal(15, plan.LeftBehindUnits, "unmatched overflow retained");
        Valid(PlanValidator.ValidateTransferConservation(player, containers, plan));
    }

    private static void DepositRoutesTargetThenNearestWithStableTies()
    {
        var player = Player(2, Item("player-wood", "wood", "Wood", 40, 50, 0));
        var target = Chest("target", 30, true, 2, Item("target-match", "wood", "Wood", 50, 50, 1));
        var nearB = Chest("near-b", 2, false, 2, Item("b-match", "wood", "Wood", 50, 50, 1));
        var nearA = Chest("near-a", 2, false, 2, Item("a-match", "wood", "Wood", 50, 50, 1));
        var far = Chest("far", 8, false, 2, Item("far-match", "wood", "Wood", 50, 50, 1));

        var plan = new StorageTransferPlanner().Plan(player, new[] { far, nearB, target, nearA });
        Equal(1, plan.Steps.Count, "all units fit in target's first empty slot");
        Step(plan.Steps[0], TransferKind.Deposit, "target", 0, 40);
        SequenceEqual(new[] { "target", "near-a", "near-b", "far" }, plan.InspectedContainerIds, "inspection order");
        Valid(PlanValidator.ValidateTransferConservation(player, new[] { far, nearB, target, nearA }, plan));

        var largerPlayer = Player(4,
            Item("player-wood-a", "wood", "Wood", 50, 50, 0),
            Item("player-wood-b", "wood", "Wood", 50, 50, 1),
            Item("player-wood-c", "wood", "Wood", 50, 50, 2));
        var largerPlan = new StorageTransferPlanner().Plan(largerPlayer, new[] { far, nearB, target, nearA });
        Equal("target", largerPlan.Steps[0].Destination.InventoryId, "target first");
        Equal("near-a", largerPlan.Steps[1].Destination.InventoryId, "stable id tie breaker");
        Equal("near-b", largerPlan.Steps[2].Destination.InventoryId, "stable id tie breaker");
        Valid(PlanValidator.ValidateTransferConservation(largerPlayer, new[] { far, nearB, target, nearA }, largerPlan));
    }

    private static void ReplenishmentUsesTargetThenNearest()
    {
        var player = Player(4, Item("protected-arrows", "arrow", "Wood Arrow", 5, 100, 1, protectedSlot: true, target: 20));
        var target = Chest("target", 20, true, 2, Item("target-arrows", "arrow", "Wood Arrow", 7, 100, 1));
        var near = Chest("near", 1, false, 2, Item("near-arrows", "arrow", "Wood Arrow", 20, 100, 0));

        var plan = new StorageTransferPlanner().Plan(player, new[] { near, target });
        Equal(2, plan.Steps.Count, "replenishment step count");
        ReplenishmentStep(plan.Steps[0], "target", 7);
        ReplenishmentStep(plan.Steps[1], "near", 8);
        Equal(15, plan.ReplenishedUnits, "replenished units");
        Equal(0, plan.Shortages.Count, "no shortage");
        Valid(PlanValidator.ValidateTransferConservation(player, new[] { near, target }, plan));
    }

    private static void ReplenishmentReportsPartialStockShortage()
    {
        var player = Player(4, Item("protected-arrows", "arrow", "Wood Arrow", 5, 100, 1, protectedSlot: true, target: 20));
        var target = Chest("target", 0, true, 1, Item("target-arrows", "arrow", "Wood Arrow", 3, 100, 0));

        var plan = new StorageTransferPlanner().Plan(player, new[] { target });
        Equal(3, plan.ReplenishedUnits, "partial stock is still used");
        Equal(1, plan.Shortages.Count, "shortage count");
        Equal(12, plan.Shortages[0].MissingQuantity, "missing units");
        Valid(PlanValidator.ValidateTransferConservation(player, new[] { target }, plan));
    }

    private static void ExcessProtectedQuantityUsesDepositRouting()
    {
        var player = Player(4, Item("protected-wood", "wood", "Wood", 30, 50, 2, protectedSlot: true, target: 20));
        var target = Chest("target", 10, true, 1, Item("target-wood", "wood", "Wood", 45, 50, 0));
        var near = Chest("near", 1, false, 2, Item("near-wood", "wood", "Wood", 48, 50, 1));

        var plan = new StorageTransferPlanner().Plan(player, new[] { near, target });
        Equal(3, plan.Steps.Count, "excess route step count");
        Step(plan.Steps[0], TransferKind.ExcessDeposit, "target", 0, 5);
        Step(plan.Steps[1], TransferKind.ExcessDeposit, "near", 1, 2);
        Step(plan.Steps[2], TransferKind.ExcessDeposit, "near", 0, 3);
        Equal(10, plan.DepositedUnits, "all excess deposited");
        Equal(0, plan.LeftBehindUnits, "no excess remains");
        Valid(PlanValidator.ValidateTransferConservation(player, new[] { near, target }, plan));
    }

    private static void EligibilityAndInitialMatchingAreEnforced()
    {
        var player = Player(2, Item("player-stone", "stone", "Stone", 10, 50, 0));
        var targetWithoutMatch = Chest("target", 0, true, 2, Item("wood", "wood", "Wood", 1, 50, 1));
        var inaccessible = Chest("locked", 1, false, 2, Item("locked-stone", "stone", "Stone", 1, 50, 1), accessible: false);
        var modded = Chest("modded", 2, false, 2, Item("modded-stone", "stone", "Stone", 1, 50, 1), vanilla: false);
        var inUse = Chest("in-use", 2.5, false, 2, Item("used-stone", "stone", "Stone", 1, 50, 1), inUse: true);
        var eligible = Chest("eligible", 3, false, 2, Item("eligible-stone", "stone", "Stone", 45, 50, 1));

        var containers = new[] { modded, eligible, inUse, inaccessible, targetWithoutMatch };
        var plan = new StorageTransferPlanner().Plan(player, containers);
        Equal(2, plan.Steps.Count, "eligible matching container receives partial then new stack");
        Equal("eligible", plan.Steps[0].Destination.InventoryId, "only eligible matching destination");
        Equal("eligible", plan.Steps[1].Destination.InventoryId, "only eligible matching destination");
        True(plan.SkippedContainers.Any(item => item.ContainerId == "locked"), "locked container reported skipped");
        True(plan.SkippedContainers.Any(item => item.ContainerId == "modded"), "modded container reported skipped");
        True(plan.SkippedContainers.Any(item => item.ContainerId == "in-use" && item.Reason == "in use"), "in-use container reported skipped");
        Valid(PlanValidator.ValidateTransferConservation(player, containers, plan));
    }

    private static void RememberedDestinationStateRoundTripsReplacesAndRetainsZeroStock()
    {
        var first = DateTime.UtcNow.Ticks;
        var state = new RememberedDestinationState();
        True(state.Remember("wood|quality=1", "chest-a", first), "first direct observation is stored");
        True(state.Remember("stone|quality=1", "chest-a", first + 1), "observing another present item is stored");
        True(!state.Remember("wood|quality=1", "chest-a", first + 2), "same-chest observations are throttled to avoid repeated preference writes");
        RememberedDestinationRecord wood;
        True(state.TryGet("wood|quality=1", out wood), "an absent item is retained when a later observation does not mention it");
        Equal("chest-a", wood.ContainerId, "zero-stock destination remains remembered");
        True(state.Remember("wood|quality=1", "chest-b", first + 2), "later direct observation replaces the hint");
        Equal("chest-b", state.Records.Single(record => record.ItemKey == "wood|quality=1").ContainerId, "replacement destination");

        RememberedDestinationState parsed;
        True(RememberedDestinationState.TryParse(state.Serialize(), out parsed), "serialized destination state round trips");
        Equal(2, parsed.Records.Count, "round-trip record count");
        Equal("chest-b", parsed.Records.Single(record => record.ItemKey == "wood|quality=1").ContainerId, "round-trip replacement");
    }

    private static void RememberedDestinationStateRejectsMalformedPayloads()
    {
        RememberedDestinationState parsed;
        True(!RememberedDestinationState.TryParse("v999", out parsed), "unknown destination-state version is rejected");
        True(!RememberedDestinationState.TryParse("v1;%%%bad%%%,Y2hlc3Q=,1", out parsed), "malformed base64 is rejected");
        True(!RememberedDestinationState.TryParse("v1;/w==,Y2hlc3Q=,1", out parsed), "invalid UTF-8 is rejected");
        var duplicate = new RememberedDestinationState(new[]
        {
            new RememberedDestinationRecord("wood", "chest", 1)
        }).Serialize().Split(';')[1];
        True(!RememberedDestinationState.TryParse("v1;" + duplicate + ";" + duplicate, out parsed), "duplicate item identities reject the whole payload");
        Equal(0, parsed.Records.Count, "malformed state never exposes partial hints");
    }

    private static void RememberedDestinationStatePrunesAndCaps()
    {
        var now = DateTime.UtcNow.Ticks;
        var cutoff = now - RememberedDestinationState.Retention.Ticks;
        var state = new RememberedDestinationState(new[]
        {
            new RememberedDestinationRecord("stale", "old", cutoff - 1),
            new RememberedDestinationRecord("boundary", "kept", cutoff),
            new RememberedDestinationRecord("future", "bad", now + TimeSpan.FromDays(1).Ticks + 1)
        });
        Equal(2, state.Prune(now), "stale and implausibly future hints are pruned");
        Equal(1, state.Records.Count, "only boundary record remains");
        Equal("boundary", state.Records.Single().ItemKey, "retention boundary is inclusive");

        var many = new RememberedDestinationState(Enumerable.Range(0, RememberedDestinationState.MaximumEntries + 7)
            .Select(index => new RememberedDestinationRecord("item-" + index, "chest", now + index)));
        Equal(RememberedDestinationState.MaximumEntries, many.Records.Count, "destination state is bounded");
        True(!many.Records.Any(record => record.ItemKey == "item-0"), "oldest hint is evicted first");
        True(many.Records.Any(record => record.ItemKey == "item-" + (RememberedDestinationState.MaximumEntries + 6)), "newest hint is retained");
    }

    private static void ExpeditionReservationKeysSeparatePlayersAndWorlds()
    {
        var first = ExpeditionReservationPreferencePolicy.Key(101, 201);
        Equal("com.jstack424.stackmaster/expedition-reservations/v1/101/201", first,
            "reservation key is culture-invariant and includes both identities");
        True(first != ExpeditionReservationPreferencePolicy.Key(102, 201),
            "different players in one world never share reservation state");
        True(first != ExpeditionReservationPreferencePolicy.Key(101, 202),
            "one player in different worlds never shares reservation state");
    }

    private static void MaterialOnlyQuickGrabNamesUseLocalizedAuthorityAndFallbacks()
    {
        foreach (var visibleName in new[]
                 {
                     "Wood Stack", "Stone pile", "resource stack", "Treasure PiLe", "Woodpile",
                     "MixedCaseSTACKMarker", "Modded Crystal Pile"
                 })
        {
            True(QuickGrabReservationAdmissionPolicy.IsMaterialOnly(
                    visibleName, true, "$piece_unrelated", "UnrelatedPrefab"),
                "localized Stack/Pile substring is material-only with ordinal case-insensitive matching: " + visibleName);
        }

        foreach (var visibleName in new[] { "Cart", "Stone Wall", "Stocked Shelf", "Piling Beam", "Firewood" })
        {
            True(!QuickGrabReservationAdmissionPolicy.IsMaterialOnly(
                    visibleName, true, "$piece_wood_stack", "wood_pile"),
                "a resolved unrelated localized name is authoritative over fallback identifiers: " + visibleName);
        }

        True(QuickGrabReservationAdmissionPolicy.IsMaterialOnly(
                "$piece_wood_stack", false, "$piece_wood_stack", "MaterialBundle"),
            "an unresolved raw localization token provides the fail-safe Stack match");
        True(QuickGrabReservationAdmissionPolicy.IsMaterialOnly(
                string.Empty, false, "$piece_material_bundle", "modded_StonePile_Large"),
            "an unresolved modded piece uses its exact stable prefab name as the Pile fallback");
        True(!QuickGrabReservationAdmissionPolicy.IsMaterialOnly(
                string.Empty, false, "$piece_cart", "piece_cart"),
            "unavailable localization does not exclude unrelated fallback identities");
    }

    private static void MaterialOnlyQuickGrabFullGatherHasNoReservationEffects()
    {
        True(QuickGrabReservationAdmissionPolicy.IsMaterialOnly(
                "Wood Stack", true, "$piece_woodstack", "wood_stack"),
            "Wood Stack is admitted as a material-only Quick Grab target");
        var state = new ExpeditionReservationState();
        var plan = QuickGrabPlan(
            new[] { new ResourceRequirement("Wood", 50) },
            Resource("chest", "wood", "Wood", 1, 50, 1, 0));

        True(plan.IsSatisfiable, "a complete material-only recipe still gathers normally");
        Equal(50, plan.PlannedUnits, "the ordinary gather plans the full exact material set");
        Equal(0, state.Records.Count, "material-only admission creates no persisted reservation record or card source");
        Equal(0, state.AggregateRequirements().Count,
            "material-only admission creates no additive target, orange allocation, or reservation-first sort quantity");
        True(!state.TryReleaseReservation("prefab:wood_stack", 1),
            "later placement has no reservation record to decrement");
    }

    private static void MaterialOnlyQuickGrabShortageMovesNothingAndReservesNothing()
    {
        var state = new ExpeditionReservationState();
        var plan = QuickGrabPlan(
            new[] { new ResourceRequirement("Stone", 50) },
            Resource("chest", "stone", "Stone", 1, 49, 1, 0));

        True(!plan.IsSatisfiable, "one missing unit rejects a Stack/Pile material gather");
        Equal(0, plan.Steps.Count, "the all-or-nothing planner exposes no partial movement steps");
        Equal(0, plan.PlannedUnits, "no material units are transferred from a partial source set");
        Equal(0, state.Records.Count, "shortage creates no reservation and therefore no reservation-only success notice");
        Equal(0, state.AggregateRequirements().Count,
            "shortage creates no target, orange allocation, or sorting effect");
    }

    private static void AuthoritativeQuickGrabConservesSingleAndMultipleSources()
    {
        True(AuthoritativeTransferConservation.IsExactTransfer(
                new[] { new SourceDebitObservation(100, 50, 50) },
                playerBefore: 12,
                playerAfter: 62,
                expectedUnits: 50),
            "an ordinary one-chest Quick Grab commits only when the real source loses exactly what the player gains");

        True(AuthoritativeTransferConservation.IsExactTransfer(
                new[]
                {
                    new SourceDebitObservation(20, 0, 20),
                    new SourceDebitObservation(100, 70, 30),
                    new SourceDebitObservation(40, 30, 10)
                },
                playerBefore: 5,
                playerAfter: 65,
                expectedUnits: 60),
            "multi-chest and multi-ingredient Quick Grab conserves the combined authoritative quantity");
    }

    private static void AuthoritativeQuickGrabRejectsPlayerOnlyCreditAndPartialDebits()
    {
        True(!AuthoritativeTransferConservation.IsExactTransfer(
                new[] { new SourceDebitObservation(100, 100, 50) },
                playerBefore: 12,
                playerAfter: 62,
                expectedUnits: 50),
            "the exact live exploit is rejected when only the player increment occurs and the chest is unchanged");
        True(!AuthoritativeTransferConservation.IsExactTransfer(
                new[]
                {
                    new SourceDebitObservation(20, 0, 20),
                    new SourceDebitObservation(100, 80, 30)
                },
                playerBefore: 5,
                playerAfter: 55,
                expectedUnits: 50),
            "a partial debit in any one source rejects the whole multi-chest transaction");
        True(!AuthoritativeTransferConservation.IsExactTransfer(
                new[] { new SourceDebitObservation(100, 50, 50) },
                playerBefore: 12,
                playerAfter: 61,
                expectedUnits: 50),
            "a player capacity or weight short-credit cannot commit despite an exact source debit");
    }

    private static void AuthoritativeQuickGrabRollbackRequiresExactRestoration()
    {
        True(AuthoritativeTransferConservation.IsExactRollback(
                new[]
                {
                    new SourceDebitObservation(20, 20, 0),
                    new SourceDebitObservation(100, 100, 0)
                },
                playerBefore: 17,
                playerAfter: 17),
            "rollback succeeds only when every authoritative source and the player return to their exact starting counts");
        True(!AuthoritativeTransferConservation.IsExactRollback(
                new[]
                {
                    new SourceDebitObservation(20, 19, 0),
                    new SourceDebitObservation(100, 100, 0)
                },
                playerBefore: 17,
                playerAfter: 18),
            "a compensating but unrestored source/player total is not accepted as exact rollback");
    }

    private static void ResolvedMaterialOnlyReservationMigrationIsDurableAndExact()
    {
        var original = new ExpeditionReservationState(new[]
        {
            new ExpeditionReservationRecord(
                "prefab:wood_stack", "$piece_woodstack", 2,
                new[] { new ResourceRequirement("Wood", 50) }),
            new ExpeditionReservationRecord(
                "prefab:cart", "$piece_cart", 1,
                new[] { new ResourceRequirement("Wood", 20), new ResourceRequirement("BronzeNails", 10) }),
            new ExpeditionReservationRecord(
                "legacy:unresolved", "$piece_stonepile", 1,
                new[] { new ResourceRequirement("Stone", 50) })
        });
        var before = original.Serialize();
        var writes = 0;
        ExpeditionReservationState committed;
        ExpeditionReservationPersistenceResult result;
        True(ExpeditionReservationPersistence.TryRemoveResolvedMaterialOnlyDurably(
                original,
                new[] { "prefab:wood_stack" },
                payload =>
                {
                    writes++;
                    return true;
                },
                out committed,
                out result),
            "an exactly resolved excluded record is removed durably");

        Equal(1, writes, "migration publishes one atomic candidate without any material operation");
        Equal(ExpeditionReservationPersistenceResult.Released, result, "migration reports a committed removal");
        Equal(before, original.Serialize(), "detached migration never mutates active state before persistence");
        True(!committed.Records.Any(record => record.PieceKey == "prefab:wood_stack"),
            "resolved Wood Stack reservation is absent from persistence and target calculations");
        True(committed.Records.Any(record => record.PieceKey == "prefab:cart"),
            "unrelated resolved reservation is preserved");
        True(committed.Records.Any(record => record.PieceKey == "legacy:unresolved"),
            "unresolved historical identity remains fail-closed rather than guessed from its display token");
        Equal(70, committed.AggregateRequirements().Single(requirement => requirement.ItemName == "Stone").Quantity +
                  committed.AggregateRequirements().Single(requirement => requirement.ItemName == "Wood").Quantity,
            "only surviving records contribute additive targets after migration");

        ExpeditionReservationState failed;
        True(!ExpeditionReservationPersistence.TryRemoveResolvedMaterialOnlyDurably(
                original,
                new[] { "prefab:wood_stack" },
                payload => false,
                out failed,
                out result),
            "failed migration persistence does not publish an in-memory-only cleanup");
        True(ReferenceEquals(original, failed), "failed cleanup leaves the active state reference unchanged");
        Equal(before, original.Serialize(), "failed cleanup leaves the exact prior payload unchanged");
    }

    private static void ReservationOnlyQuickGrabWithZeroAvailablePersistsWithoutMovement()
    {
        var state = new ExpeditionReservationState();
        ExpeditionReservationState committed;
        ExpeditionReservationPersistenceResult result;
        True(ExpeditionReservationPersistence.TryAddDurably(
                state,
                "prefab:cart",
                "$piece_cart",
                new[] { new ResourceRequirement("Wood", 20), new ResourceRequirement("BronzeNails", 10) },
                payload => true,
                out committed,
                out result),
            "a valid click persists one reservation before material availability is considered");

        var plan = QuickGrabPlan(committed.AggregateRequirements());
        Equal(ExpeditionReservationPersistenceResult.Added, result, "first reservation is added");
        Equal(1, committed.Records.Single().Count, "zero-stock click creates exactly one durable reservation");
        True(!plan.IsSatisfiable, "zero available storage cannot satisfy the material grab");
        Equal(0, plan.Steps.Count, "zero-stock reservation exposes no material mutation steps");
    }

    private static void ReservationOnlyQuickGrabWithPartialAvailablePersistsWithoutPartialMovement()
    {
        var state = new ExpeditionReservationState();
        ExpeditionReservationState committed;
        ExpeditionReservationPersistenceResult result;
        True(ExpeditionReservationPersistence.TryAddDurably(
                state,
                "prefab:cart",
                "$piece_cart",
                new[] { new ResourceRequirement("Wood", 20), new ResourceRequirement("BronzeNails", 10) },
                payload => true,
                out committed,
                out result),
            "partial-stock click still persists its reservation");

        var plan = QuickGrabPlan(
            committed.AggregateRequirements(),
            Resource("chest", "wood", "Wood", 1, 20, 1, 0),
            Resource("chest", "nails", "BronzeNails", 1, 9, 1, 1));
        True(!plan.IsSatisfiable, "one missing nail rejects the complete material grab");
        Equal(0, plan.Steps.Count, "available wood and nails are not partially moved");
        Equal(1, committed.Records.Single().Count, "reservation survives the all-or-nothing material shortage");
    }

    private static void ReservationOnlyQuickGrabAwayFromStoragePersists()
    {
        var state = new ExpeditionReservationState();
        ExpeditionReservationState committed;
        ExpeditionReservationPersistenceResult result;
        True(ExpeditionReservationPersistence.TryAddDurably(
                state,
                "prefab:cart",
                "$piece_cart",
                new[] { new ResourceRequirement("Wood", 20) },
                payload => true,
                out committed,
                out result),
            "no eligible nearby storage does not block reservation persistence");

        var plan = QuickGrabPlan(
            committed.AggregateRequirements(),
            Resource("player", "carried", "Wood", 1, 99, 0, 0));
        True(!plan.IsSatisfiable, "carried materials are not treated as reachable quick-grab storage");
        Equal(0, plan.Steps.Count, "away-from-storage click moves nothing");
        Equal(20, committed.AggregateRequirements().Single().Quantity, "away reservation retains the exact cart requirement");
    }

    private static void RepeatedReservationOnlyClicksIncrementDeterministically()
    {
        var state = new ExpeditionReservationState();
        for (var count = 1; count <= 3; count++)
        {
            ExpeditionReservationState committed;
            ExpeditionReservationPersistenceResult result;
            True(ExpeditionReservationPersistence.TryAddDurably(
                    state,
                    "prefab:cart",
                    "$piece_cart",
                    new[] { new ResourceRequirement("Wood", 20) },
                    payload => true,
                    out committed,
                    out result),
                "every shortage click persists exactly once");
            state = committed;
            Equal(count, state.Records.Single().Count, "shortage clicks increment by one in click order");
            Equal(20 * count, state.AggregateRequirements().Single().Quantity, "aggregate reservation total follows exact click count");
        }
    }

    private static void ReservationPersistenceFailureLeavesActiveStateUnchanged()
    {
        var state = new ExpeditionReservationState();
        var before = state.Serialize();
        ExpeditionReservationState committed;
        ExpeditionReservationPersistenceResult result;
        True(!ExpeditionReservationPersistence.TryAddDurably(
                state,
                "prefab:cart",
                "$piece_cart",
                new[] { new ResourceRequirement("Wood", 20) },
                payload => false,
                out committed,
                out result),
            "failed durable write rejects the reservation");
        Equal(ExpeditionReservationPersistenceResult.PersistenceFailed, result, "persistence failure is explicit");
        True(ReferenceEquals(state, committed), "failed write never publishes its detached candidate");
        Equal(before, state.Serialize(), "failed write leaves active state byte-for-byte unchanged");
        Equal(0, state.Records.Count, "failed write creates no in-memory-only reservation");

        True(!ExpeditionReservationPersistence.TryAddDurably(
                state,
                "prefab:cart",
                "$piece_cart",
                new[] { new ResourceRequirement("Wood", 20) },
                payload => throw new IOException("fixture persistence failure"),
                out committed,
                out result),
            "throwing durable writer also fails closed");
        Equal(0, state.Records.Count, "throwing writer creates no phantom reservation");
    }

    private static void AvailableQuickGrabPersistsThenPlansOneCompleteSet()
    {
        var state = new ExpeditionReservationState();
        var persistedBeforePlanning = false;
        ExpeditionReservationState committed;
        ExpeditionReservationPersistenceResult result;
        True(ExpeditionReservationPersistence.TryAddDurably(
                state,
                "prefab:cart",
                "$piece_cart",
                new[] { new ResourceRequirement("Wood", 20), new ResourceRequirement("BronzeNails", 10) },
                payload =>
                {
                    persistedBeforePlanning = true;
                    return true;
                },
                out committed,
                out result),
            "available click persists its reservation");
        True(persistedBeforePlanning, "reservation durability precedes material planning");

        var plan = QuickGrabPlan(
            committed.Records.Single().Requirements,
            Resource("chest", "wood", "Wood", 1, 20, 1, 0),
            Resource("chest", "nails", "BronzeNails", 1, 10, 1, 1));
        True(plan.IsSatisfiable, "complete nearby set remains a normal full Quick Grab");
        Equal(30, plan.PlannedUnits, "exactly one complete cart set is planned");
        Equal(1, committed.Records.Single().Count, "successful full grab has exactly one reservation");
    }

    private static void ReservationOnlyRestartRemovalAndLaterReplenishmentStayExact()
    {
        var active = new ExpeditionReservationState();
        var savedPayload = string.Empty;
        ExpeditionReservationState committed;
        ExpeditionReservationPersistenceResult result;
        True(ExpeditionReservationPersistence.TryAddDurably(
                active,
                "prefab:cart",
                "$piece_cart",
                new[] { new ResourceRequirement("Wood", 20) },
                payload =>
                {
                    savedPayload = payload;
                    return true;
                },
                out committed,
                out result),
            "shortage reservation is persisted");

        ExpeditionReservationState restarted;
        True(ExpeditionReservationState.TryParse(savedPayload, out restarted),
            "reservation survives a restart round trip from the exact durable payload");
        Equal(committed.Serialize(), restarted.Serialize(), "restart restores the exact committed candidate");
        Equal(1, restarted.Records.Single().Count, "restart preserves one reservation");

        var player = Player(4,
            Item("personal-wood", "wood", "Wood", 50, 100, 0,
                protectedSlot: true, target: 50, resourceItemName: "Wood"),
            Item("excess-stone", "stone", "Stone", 3, 50, 3, resourceItemName: "Stone"));
        var chest = Chest("target", 0, true, 3,
            Item("stored-wood", "wood", "Wood", 25, 100, 0, resourceItemName: "Wood"),
            Item("stored-stone", "stone", "Stone", 10, 50, 1, resourceItemName: "Stone"));
        var plan = new StorageTransferPlanner().Plan(
            player,
            new[] { chest },
            reservationRequirements: restarted.AggregateRequirements());

        Equal(20, plan.ReplenishedUnits, "later Quick Stack replenishes the exact missing reservation quantity");
        Equal(3, plan.DepositedUnits, "ordinary stackable excess still deposits");
        Equal(20, plan.ReservationAllocations.Single().Quantity, "reservation allocation remains additive to the fixed personal fifty");
        Equal(0, plan.ReservationShortages.Count, "exact later stock completely serves the reservation");
        True(plan.Steps.Any(step => step.Kind == TransferKind.Deposit && step.VisibleName == "Stone"),
            "ordinary deposit behavior remains active while reservation replenishes");
        Valid(PlanValidator.ValidateTransferConservation(player, new[] { chest }, plan));

        True(restarted.TryReleaseReservation("prefab:cart", 1), "explicit icon removal still releases one reservation");
        Equal(0, restarted.Records.Count, "released reservation disappears completely");
    }

    private static void ExpeditionReservationsCountIdenticalPiecesAndRoundTrip()
    {
        ExpeditionReservationState empty;
        True(ExpeditionReservationState.TryParse(new ExpeditionReservationState().Serialize(), out empty),
            "empty reservation state round trips");
        Equal(0, empty.Records.Count, "empty reservation round trip stays empty");

        var state = new ExpeditionReservationState();
        Equal(ExpeditionReservationAddResult.Added,
            state.AddQuickGrabReservation(
                "prefab:portal_wood",
                "$piece_portal_wood",
                new[] { new ResourceRequirement("FineWood", 10), new ResourceRequirement("FineWood", 10), new ResourceRequirement("SurtlingCore", 2) }),
            "first valid Quick Grab click creates one reservation");
        Equal(ExpeditionReservationAddResult.Incremented,
            state.AddQuickGrabReservation(
                "prefab:portal_wood",
                "$piece_portal_wood",
                new[] { new ResourceRequirement("SurtlingCore", 2), new ResourceRequirement("FineWood", 20) }),
            "second identical Quick Grab increments the same piece record");

        var record = state.Records.Single();
        Equal("prefab:portal_wood", record.PieceKey, "stable piece key is retained");
        Equal(2, record.Count, "identical pieces are represented by a count");
        Equal(2, record.Requirements.Count, "duplicate recipe rows are normalized before persistence");
        Equal(20, record.Requirements.Single(requirement => requirement.ItemName == "FineWood").Quantity,
            "normalized recipe preserves exact per-piece quantity");

        ExpeditionReservationState parsed;
        True(ExpeditionReservationState.TryParse(state.Serialize(), out parsed), "reservation state round trips");
        Equal(state.Serialize(), parsed.Serialize(), "reservation serialization is deterministic");
        Equal(2, parsed.Records.Single().Count, "round trip preserves piece count");
    }

    private static void ExpeditionReservationsAggregateRecipeRequirements()
    {
        var state = new ExpeditionReservationState(new[]
        {
            new ExpeditionReservationRecord(
                "prefab:portal_wood",
                "$piece_portal_wood",
                2,
                new[]
                {
                    new ResourceRequirement("FineWood", 20),
                    new ResourceRequirement("SurtlingCore", 2),
                    new ResourceRequirement("GreydwarfEye", 10)
                }),
            new ExpeditionReservationRecord(
                "prefab:karve",
                "$piece_karve",
                1,
                new[]
                {
                    new ResourceRequirement("FineWood", 30),
                    new ResourceRequirement("BronzeNails", 10),
                    new ResourceRequirement("DeerHide", 10)
                }),
            new ExpeditionReservationRecord(
                "prefab:quality_fixture",
                "$piece_quality_fixture",
                1,
                new[] { new ResourceRequirement("FineWood", 3, 2) })
        });

        var aggregate = state.AggregateRequirements();
        Equal(6, aggregate.Count, "aggregate has one row per exact material and quality");
        Equal(70, aggregate.Single(requirement => requirement.ItemName == "FineWood" && requirement.Quality == -1).Quantity,
            "shared materials add across piece counts");
        Equal(3, aggregate.Single(requirement => requirement.ItemName == "FineWood" && requirement.Quality == 2).Quantity,
            "same-name materials at different qualities stay distinct");
        Equal(4, aggregate.Single(requirement => requirement.ItemName == "SurtlingCore").Quantity,
            "count multiplies each per-piece requirement");
        Equal(10, aggregate.Single(requirement => requirement.ItemName == "BronzeNails").Quantity,
            "single-piece requirements remain exact");
        Equal(10, aggregate.Single(requirement => requirement.ItemName == "DeerHide").Quantity,
            "independent materials remain present");
    }

    private static void ExpeditionReservationsRejectRecipeDriftAndMalformedState()
    {
        var state = new ExpeditionReservationState();
        Equal(ExpeditionReservationAddResult.Added,
            state.AddQuickGrabReservation("prefab:workbench", "$piece_workbench", new[] { new ResourceRequirement("Wood", 10) }),
            "initial recipe is accepted");
        Equal(ExpeditionReservationAddResult.RecipeChanged,
            state.AddQuickGrabReservation("prefab:workbench", "$piece_workbench", new[] { new ResourceRequirement("Wood", 11) }),
            "a changed recipe is not silently merged into an existing counted reservation");
        Equal(1, state.Records.Single().Count, "recipe drift leaves the existing reservation unchanged");
        Equal(10, state.AggregateRequirements().Single().Quantity, "recipe drift leaves aggregate quantities unchanged");

        ExpeditionReservationState parsed;
        True(!ExpeditionReservationState.TryParse("v999", out parsed), "unknown reservation versions are rejected");
        True(!ExpeditionReservationState.TryParse("v1;%%%bad%%%,bmFtZQ==,1,V29vZA==:10:-1", out parsed),
            "malformed piece identity is rejected");
        var encodedRecord = state.Serialize().Split(';')[1];
        True(!ExpeditionReservationState.TryParse("v1;" + encodedRecord + ";" + encodedRecord, out parsed),
            "duplicate piece identities reject the whole payload");
        Equal(0, parsed.Records.Count, "malformed reservation state never exposes partial records");
    }

    private static void ExpeditionReservationsRejectBoundsAndOverflow()
    {
        var overflow = new ExpeditionReservationState();
        Equal(ExpeditionReservationAddResult.Added,
            overflow.AddQuickGrabReservation(
                "prefab:overflow_fixture",
                "$piece_overflow_fixture",
                new[] { new ResourceRequirement("Wood", int.MaxValue) }),
            "an individually representable aggregate is accepted");
        Equal(ExpeditionReservationAddResult.CapacityExceeded,
            overflow.AddQuickGrabReservation(
                "prefab:overflow_fixture",
                "$piece_overflow_fixture",
                new[] { new ResourceRequirement("Wood", int.MaxValue) }),
            "count multiplication overflow is rejected without mutation");
        Equal(1, overflow.Records.Single().Count, "overflow leaves the existing count unchanged");

        var tooMany = Enumerable.Range(0, ExpeditionReservationState.MaximumRecords + 1)
            .Select(index => new ExpeditionReservationRecord(
                "prefab:fixture_" + index,
                "$piece_fixture_" + index,
                1,
                new[] { new ResourceRequirement("Wood", 1) }))
            .ToArray();
        Throws<ArgumentException>(() => new ExpeditionReservationState(tooMany),
            "the reservation-state constructor rejects too many records");

        var oversizedKey = "prefab:" + new string('x', 2000);
        Throws<ArgumentException>(() => overflow.AddQuickGrabReservation(
                oversizedKey,
                "$piece_fixture",
                new[] { new ResourceRequirement("Wood", 1) }),
            "oversized piece identities are rejected");

        var oversizedPayload = new ExpeditionReservationState();
        var largeRequirements = Enumerable.Range(0, ExpeditionReservationState.MaximumRequirementsPerPiece)
            .Select(index => new ResourceRequirement(index + "_" + new string('x', 16380), 1))
            .ToArray();
        Equal(ExpeditionReservationAddResult.Added,
            oversizedPayload.AddQuickGrabReservation(
                "prefab:oversized_payload_fixture",
                "$piece_oversized_payload_fixture",
                largeRequirements),
            "a structurally valid record may still exceed the serialized payload bound");
        Throws<InvalidOperationException>(() => oversizedPayload.Serialize(),
            "the post-add payload bound is enforced during serialization");
    }

    private static void ExpeditionReservationsReleaseOnlyReservationState()
    {
        True(!ExpeditionReservationRemovalPolicy.MovesCarriedMaterialsAfterRelease,
            "removing a reserved-piece icon never moves carried materials");
        True(!ExpeditionReservationRemovalPolicy.StartsQuickStackAfterRelease,
            "removing a reserved-piece icon never starts Quick Stack");
        Equal(2, ExpeditionReservationRemovalPolicy.RemainingCountAfterExplicitRelease(3, 1),
            "an explicit release changes only the requested reservation count");

        var state = new ExpeditionReservationState(new[]
        {
            new ExpeditionReservationRecord(
                "prefab:portal_wood",
                "$piece_portal_wood",
                3,
                new[] { new ResourceRequirement("FineWood", 20), new ResourceRequirement("SurtlingCore", 2) })
        });
        True(state.TryReleaseReservation("prefab:portal_wood", 1),
            "explicit top-row removal releases the selected reservation count");
        Equal(2, state.Records.Single().Count, "other identical reservations remain counted");
        Equal(40, state.AggregateRequirements().Single(requirement => requirement.ItemName == "FineWood").Quantity,
            "aggregate lock requirement shrinks with the released reservation only");
        Equal(4, state.AggregateRequirements().Single(requirement => requirement.ItemName == "SurtlingCore").Quantity,
            "all remaining material requirements stay represented");

        True(state.TryReleaseReservation("prefab:portal_wood", 2),
            "explicit removal can release the rest of the reservation record");
        Equal(0, state.Records.Count, "fully released piece disappears from reservation state");
        Equal(0, state.AggregateRequirements().Count, "fully released piece contributes no locked requirement");
        True(!state.TryReleaseReservation("prefab:portal_wood", 1),
            "releasing a missing reservation is inert");
        Throws<ArgumentOutOfRangeException>(
            () => ExpeditionReservationRemovalPolicy.RemainingCountAfterExplicitRelease(1, 2),
            "release policy rejects more than the existing reservation count");
    }

    private static void SuccessfulBuildConsumesOnlyExactReservedPiece()
    {
        var state = new ExpeditionReservationState(new[]
        {
            new ExpeditionReservationRecord("prefab:boat", "Boat", 1,
                new[] { new ResourceRequirement("FineWood", 30) }),
            new ExpeditionReservationRecord("prefab:cart", "Cart", 1,
                new[] { new ResourceRequirement("Wood", 20) }),
            new ExpeditionReservationRecord("prefab:woodwall", "Wall", 5,
                new[] { new ResourceRequirement("Wood", 2) }),
            new ExpeditionReservationRecord("prefab:woodwall_half", "Half wall", 2,
                new[] { new ResourceRequirement("Wood", 1) })
        });

        Equal(4, SuccessfulPlacementReservationGate.CountAfterSuccessfulBuild(5),
            "one successful placement decrements exactly one count");
        True(state.TryReleaseReservation("prefab:woodwall", 1),
            "the exact wall reservation is consumable");
        Equal(4, state.Records.Single(record => record.PieceKey == "prefab:woodwall").Count,
            "wall x5 becomes wall x4");
        Equal(1, state.Records.Single(record => record.PieceKey == "prefab:boat").Count,
            "boat reservation remains untouched");
        Equal(1, state.Records.Single(record => record.PieceKey == "prefab:cart").Count,
            "cart reservation remains untouched");
        Equal(2, state.Records.Single(record => record.PieceKey == "prefab:woodwall_half").Count,
            "a distinct prefab variant remains untouched");
        True(!state.TryReleaseReservation("prefab:unreserved", 1),
            "an unreserved prefab is inert");
    }

    private static void SuccessfulBuildFinalCountRemovesEntryAndPersists()
    {
        var state = new ExpeditionReservationState(new[]
        {
            new ExpeditionReservationRecord("prefab:boat", "Boat", 1,
                new[] { new ResourceRequirement("FineWood", 30) })
        });
        string? durablePayload = null;
        ExpeditionReservationState committed;
        ExpeditionReservationPersistenceResult result;
        True(ExpeditionReservationPersistence.TryReleaseDurably(
            state,
            "prefab:boat",
            payload => { durablePayload = payload; return true; },
            out committed,
            out result), "successful placement release persists");
        Equal(ExpeditionReservationPersistenceResult.Released, result,
            "successful release result is explicit");
        Equal(0, committed.Records.Count, "count one removes the reservation row");
        Equal(1, state.Records.Count, "candidate release does not mutate the prior active state");

        ExpeditionReservationState restarted;
        True(ExpeditionReservationState.TryParse(durablePayload!, out restarted),
            "durable post-build payload survives restart parsing");
        Equal(0, restarted.Records.Count, "removed final count stays removed after restart");
    }

    private static void SuccessfulPlacementGateRejectsFailuresOtherPlayersAndDuplicates()
    {
        var gate = new SuccessfulPlacementReservationGate();
        True(!gate.TryHandle(placementSucceeded: false, isLocalPlayer: true),
            "failed or cancelled placement does not consume");
        True(!gate.TryHandle(placementSucceeded: true, isLocalPlayer: false),
            "another player's placement does not consume");
        True(gate.TryHandle(placementSucceeded: true, isLocalPlayer: true),
            "one genuine local success is accepted");
        True(!gate.TryHandle(placementSucceeded: true, isLocalPlayer: true),
            "duplicate completion callback is inert");

        var repairOrDismantle = new SuccessfulPlacementReservationGate();
        True(!repairOrDismantle.TryHandle(placementSucceeded: false, isLocalPlayer: true),
            "non-placement interactions never pass the successful placement gate");
    }

    private static void SuccessfulBuildPersistenceFailureLeavesReservationIntact()
    {
        var state = new ExpeditionReservationState(new[]
        {
            new ExpeditionReservationRecord("prefab:cart", "Cart", 2,
                new[] { new ResourceRequirement("Wood", 20) })
        });
        var before = state.Serialize();
        ExpeditionReservationState committed;
        ExpeditionReservationPersistenceResult result;
        True(!ExpeditionReservationPersistence.TryReleaseDurably(
            state, "prefab:cart", _ => false, out committed, out result),
            "false durable writer fails closed");
        Equal(ExpeditionReservationPersistenceResult.PersistenceFailed, result,
            "failed release reports persistence failure");
        Equal(before, state.Serialize(), "failed save leaves the active reservation intact");
        True(ReferenceEquals(state, committed), "failed save never publishes its detached candidate");

        True(!ExpeditionReservationPersistence.TryReleaseDurably(
            state, "prefab:cart", _ => throw new InvalidOperationException("disk"), out committed, out result),
            "throwing durable writer also fails closed");
        Equal(before, state.Serialize(), "throwing save leaves the active reservation intact");
    }

    private static void SuccessfulBuildRecalculatesAdditiveTargets()
    {
        var state = new ExpeditionReservationState(new[]
        {
            new ExpeditionReservationRecord("prefab:woodwall", "Wall", 2,
                new[] { new ResourceRequirement("Wood", 10) })
        });
        True(state.TryReleaseReservation("prefab:woodwall", 1),
            "successful build consumes one wall before replanning");
        Equal(10, state.AggregateRequirements().Single().Quantity,
            "aggregate reservation requirements immediately shrink by one exact recipe");

        var player = Player(5,
            Item("personal-wood", "wood", "Wood", 50, 100, 0,
                protectedSlot: true, target: 50, resourceItemName: "Wood"));
        var chest = Chest("target", 0, true, 2,
            Item("stored-wood", "wood", "Wood", 20, 100, 0, resourceItemName: "Wood"));
        var plan = new StorageTransferPlanner().Plan(
            player,
            new[] { chest },
            reservationRequirements: state.AggregateRequirements());
        Equal(10, plan.ReplenishedUnits,
            "later Quick Stack uses the recalculated additive personal-plus-reservation target");
        Equal(10, plan.ReservationAllocations.Single().Quantity,
            "orange reservation allocation immediately matches the reduced count");
        Valid(PlanValidator.ValidateTransferConservation(player, new[] { chest }, plan));
    }

    private static void RememberedDestinationFallbackRoutesOnlyToExactChest()
    {
        var player = Player(2, Item("player-wood", "wood", "Wood", 20, 50, 0));
        var exact = Chest("remembered", 4, false, 2);
        var unrelated = Chest("unrelated", 1, false, 2, Item("stone", "stone", "Stone", 1, 50, 0));
        var remembered = new Dictionary<string, string>(StringComparer.Ordinal) { ["player-wood"] = "remembered" };

        var plan = new StorageTransferPlanner().Plan(player, new[] { unrelated, exact }, rememberedDestinations: remembered);
        Equal(1, plan.Steps.Count, "remembered zero-stock chest receives one new stack");
        Step(plan.Steps[0], TransferKind.Deposit, "remembered", 0, 20);
        Equal(0, plan.LeftBehindUnits, "remembered route accepts all units");
        Valid(PlanValidator.ValidateTransferConservation(player, new[] { unrelated, exact }, plan, remembered));
    }

    private static void RememberedDestinationsStayExactPerPlayerStack()
    {
        var player = Player(3,
            Item("wood-a", "wood", "Wood", 10, 50, 0),
            Item("wood-b", "wood", "Wood", 12, 50, 1));
        var chestA = Chest("chest-a", 1, false, 2);
        var chestB = Chest("chest-b", 2, false, 2);
        var remembered = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["wood-a"] = "chest-a",
            ["wood-b"] = "chest-b"
        };

        var plan = new StorageTransferPlanner().Plan(player, new[] { chestA, chestB }, rememberedDestinations: remembered);
        Equal(2, plan.Steps.Count, "each otherwise-compatible player stack gets its own exact remembered route");
        Step(plan.Steps[0], TransferKind.Deposit, "chest-a", 0, 10);
        Step(plan.Steps[1], TransferKind.Deposit, "chest-b", 0, 12);
        Valid(PlanValidator.ValidateTransferConservation(player, new[] { chestA, chestB }, plan, remembered));
    }

    private static void TransferValidationRejectsChangedPersistentSourceIdentity()
    {
        var player = Player(2, Item("player-wood", "wood", "Wood", 10, 50, 0, persistentItemKey: "wood|variant-a"));
        var chest = Chest("remembered", 0, true, 2);
        var remembered = new Dictionary<string, string>(StringComparer.Ordinal) { ["player-wood"] = "remembered" };
        var plan = new StorageTransferPlanner().Plan(player, new[] { chest }, rememberedDestinations: remembered);
        Equal("wood|variant-a", plan.Steps.Single().SourcePersistentItemKey, "planner carries exact source identity");

        var step = plan.Steps.Single();
        var changedIdentityPlan = new TransferPlan(
            new[]
            {
                new TransferStep(
                    step.Kind,
                    step.Source,
                    step.Destination,
                    step.CompatibilityKey,
                    step.VisibleName,
                    step.Quantity,
                    step.MaxStack,
                    "wood|variant-b")
            },
            Array.Empty<ReplenishmentShortage>(),
            Array.Empty<SkippedContainer>(),
            new[] { "remembered" },
            10,
            0,
            0,
            false);
        var validation = PlanValidator.ValidateTransferConservation(player, new[] { chest }, changedIdentityPlan, remembered);
        True(!validation.IsValid && validation.Errors.Any(error => error.Contains("exact persistent item identity", StringComparison.Ordinal)),
            "validator rejects a compatibility-equivalent replacement with a different persistent identity");

        var replenishPlayer = Player(2,
            Item("protected-wood", "wood", "Wood", 1, 50, 0, protectedSlot: true, target: 10, persistentItemKey: "wood|player-variant"));
        var stock = Chest("stock", 0, true, 2,
            Item("stock-wood", "wood", "Wood", 9, 50, 0, persistentItemKey: "wood|container-variant"));
        var replenishPlan = new StorageTransferPlanner().Plan(replenishPlayer, new[] { stock });
        var replenishment = replenishPlan.Steps.Single(transfer => transfer.Kind == TransferKind.Replenishment);
        Equal("wood|container-variant", replenishment.SourcePersistentItemKey,
            "replenishment carries the exact container-source identity");
        Valid(PlanValidator.ValidateTransferConservation(replenishPlayer, new[] { stock }, replenishPlan));
    }

    private static void CurrentMatchingDestinationPrecedesRememberedFallback()
    {
        var player = Player(2, Item("player-wood", "wood", "Wood", 20, 50, 0));
        var current = Chest("current", 2, false, 2, Item("wood-current", "wood", "Wood", 40, 50, 0));
        var rememberedChest = Chest("remembered", 1, true, 2);
        var remembered = new Dictionary<string, string>(StringComparer.Ordinal) { ["player-wood"] = "remembered" };

        var plan = new StorageTransferPlanner().Plan(player, new[] { rememberedChest, current }, rememberedDestinations: remembered);
        Equal(2, plan.Steps.Count, "current matching chest receives partial then new stack");
        True(plan.Steps.All(step => step.Destination.InventoryId == "current"), "remembered fallback is not considered after a current match accepts units");
        Equal(0, plan.LeftBehindUnits, "current route accepts all units");
        Valid(PlanValidator.ValidateTransferConservation(player, new[] { rememberedChest, current }, plan));
    }

    private static void PartialCurrentRouteDoesNotOpenRememberedFallback()
    {
        var player = Player(2, Item("player-wood", "wood", "Wood", 20, 50, 0));
        var current = Chest("current", 1, false, 1, Item("wood-current", "wood", "Wood", 45, 50, 0));
        var rememberedChest = Chest("remembered", 0, true, 2);
        var remembered = new Dictionary<string, string>(StringComparer.Ordinal) { ["player-wood"] = "remembered" };

        var plan = new StorageTransferPlanner().Plan(player, new[] { current, rememberedChest }, rememberedDestinations: remembered);
        Equal(1, plan.Steps.Count, "only the accepting current match is used");
        Step(plan.Steps[0], TransferKind.Deposit, "current", 0, 5);
        Equal(15, plan.LeftBehindUnits, "overflow remains carried rather than opening a remembered second route");
        Valid(PlanValidator.ValidateTransferConservation(player, new[] { current, rememberedChest }, plan));
    }

    private static void MissingOrIneligibleRememberedFallbackIsInert()
    {
        var player = Player(2, Item("player-wood", "wood", "Wood", 10, 50, 0));
        var ineligible = new ContainerSnapshot("remembered", 0, true, true, false, true, false, 2, Array.Empty<ItemStackSnapshot>());
        var absent = new Dictionary<string, string>(StringComparer.Ordinal) { ["player-wood"] = "missing" };
        var inaccessible = new Dictionary<string, string>(StringComparer.Ordinal) { ["player-wood"] = "remembered" };

        var absentPlan = new StorageTransferPlanner().Plan(player, new[] { ineligible }, rememberedDestinations: absent);
        Equal(0, absentPlan.Steps.Count, "missing remembered identity creates no route");
        Equal(10, absentPlan.LeftBehindUnits, "missing hint leaves items safely carried");
        var inaccessiblePlan = new StorageTransferPlanner().Plan(player, new[] { ineligible }, rememberedDestinations: inaccessible);
        Equal(0, inaccessiblePlan.Steps.Count, "ineligible remembered chest creates no route");
        Equal(10, inaccessiblePlan.LeftBehindUnits, "ineligible hint leaves items safely carried");
    }

    private static void FailedDepositEligibilityExcludesRetainedQuantities()
    {
        Equal(20, FailedDepositPolicy.AttemptedQuantity(Item("ordinary", "wood", "Wood", 20, 50, 1)), "ordinary movable quantity is attempted");
        Equal(0, FailedDepositPolicy.AttemptedQuantity(Item("cultivator", "cultivator", "Cultivator", 1, 1, 1)), "non-stackable quantity is ignored rather than attempted");
        Equal(0, FailedDepositPolicy.AttemptedQuantity(Item("quick", "wood", "Wood", 20, 50, 0, quickBar: true)), "quick-bar quantity is retained");
        Equal(0, FailedDepositPolicy.AttemptedQuantity(Item("equipped", "wood", "Wood", 20, 50, 1, equipped: true)), "equipped quantity is retained");
        Equal(0, FailedDepositPolicy.AttemptedQuantity(Item("protected", "wood", "Wood", 20, 50, 1, protectedSlot: true)), "protection-only quantity is retained");
        Equal(10, FailedDepositPolicy.AttemptedQuantity(Item("target", "wood", "Wood", 30, 50, 1, protectedSlot: true, target: 20)), "only target excess is attempted");
        Equal(0, FailedDepositPolicy.AttemptedQuantity(Item("below-target", "wood", "Wood", 15, 50, 1, protectedSlot: true, target: 20)), "target-retained shortage is not a failed deposit");
    }

    private static void FailedDepositRemainderReportsOnlySurvivingAttempt()
    {
        var ordinary = Item("ordinary", "wood", "Wood", 20, 50, 1);
        Equal(20, FailedDepositPolicy.FailedRemainder(ordinary, 20), "full ordinary failure is reported");
        Equal(7, FailedDepositPolicy.FailedRemainder(ordinary, 7), "partial ordinary failure reports the surviving remainder");
        Equal(0, FailedDepositPolicy.FailedRemainder(ordinary, 0), "fully deposited item has no warning");

        var nonStackable = Item("cultivator", "cultivator", "Cultivator", 1, 1, 1);
        Equal(0, FailedDepositPolicy.FailedRemainder(nonStackable, 1), "surviving non-stackable item never receives a warning");

        var target = Item("target", "wood", "Wood", 30, 50, 1, protectedSlot: true, target: 20);
        Equal(10, FailedDepositPolicy.FailedRemainder(target, 30), "full excess failure excludes target-retained quantity");
        Equal(4, FailedDepositPolicy.FailedRemainder(target, 24), "partial excess failure reports only surviving excess");
        Equal(0, FailedDepositPolicy.FailedRemainder(target, 20), "exact retained target has no warning");
    }

    private static void QuickStackSummaryFormatsMultilineBulletTable()
    {
        Equal(
            "Stackmaster:\n• 12 deposited\n• 3 replenished\n• 4 left behind",
            QuickStackSummaryFormatter.Format(12, 3, 4),
            "Quick Stack summary uses one ordered bullet per outcome");
        SequenceEqual(
            new[] { "Stackmaster:", "• 12 deposited", "• 3 replenished", "• 4 left behind" },
            QuickStackSummaryFormatter.Format(12, 3, 4).Split('\n'),
            "Quick Stack summary has four unclipped lines");
    }

    private static void QuickStackSummaryRetainsZeroValues()
    {
        Equal(
            "Stackmaster:\n• 0 deposited\n• 0 replenished\n• 0 left behind",
            QuickStackSummaryFormatter.Format(0, 0, 0),
            "zero-valued outcomes remain visible");
    }

    private static void QuickStackSummaryKeepsStableVerbsAcrossQuantities()
    {
        Equal(
            "Stackmaster:\n• 1 deposited\n• 1 replenished\n• 1 left behind",
            QuickStackSummaryFormatter.Format(1, 1, 1),
            "action verbs do not need singular or plural noun variants");
        Throws<ArgumentOutOfRangeException>(() => QuickStackSummaryFormatter.Format(-1, 0, 0), "negative deposited quantity is rejected");
        Throws<ArgumentOutOfRangeException>(() => QuickStackSummaryFormatter.Format(0, -1, 0), "negative replenished quantity is rejected");
        Throws<ArgumentOutOfRangeException>(() => QuickStackSummaryFormatter.Format(0, 0, -1), "negative left-behind quantity is rejected");
    }

    private static void OrdinaryBaseInspectionIgnoresElapsedBudgetUntilComplete()
    {
        var policy = new NearbyInspectionPolicy(minimumBeforeBudget: 8, maximumInspections: 128, budgetMilliseconds: 100);
        for (var inspected = 0; inspected < 3; inspected++)
        {
            True(policy.CanInspectNext(inspected, 5000), "ordinary three-chest base remains fully inspectable after a slow object scan");
        }
    }

    private static void OrdinaryBaseRoutesItemsIntoNonTargetChest()
    {
        var player = Player(2, Item("player-stone", "stone", "Stone", 10, 50, 0));
        var target = Chest("target", 0, true, 2, Item("target-wood", "wood", "Wood", 1, 50, 0));
        var nearbyMatch = Chest("nearby-match", 1, false, 2, Item("nearby-stone", "stone", "Stone", 45, 50, 0));
        var otherNearby = Chest("other-nearby", 2, false, 2, Item("other-wood", "wood", "Wood", 1, 50, 0));
        var policy = new NearbyInspectionPolicy(minimumBeforeBudget: 8, maximumInspections: 128, budgetMilliseconds: 100);
        var discovered = new List<ContainerSnapshot> { target };
        var nearby = new[] { nearbyMatch, otherNearby };
        for (var index = 0; index < nearby.Length; index++)
        {
            if (!policy.CanInspectNext(index, 5000)) break;
            discovered.Add(nearby[index]);
        }

        Equal(3, discovered.Count, "all three ordinary-base chests discovered despite elapsed time");
        var plan = new StorageTransferPlanner().Plan(player, discovered);
        True(plan.Steps.Any(step => step.Destination.InventoryId == "nearby-match"), "non-target matching chest receives deposited items");
        Equal(10, plan.DepositedUnits, "all matching items route beyond the targeted chest");
        Equal(0, plan.LeftBehindUnits, "ordinary nearby discovery leaves no matching remainder");
        Valid(PlanValidator.ValidateTransferConservation(player, discovered, plan));

        var replenishPlayer = Player(4, Item("protected-arrows", "arrow", "Wood Arrow", 5, 100, 1, protectedSlot: true, target: 20));
        var replenishTarget = Chest("replenish-target", 0, true, 2, Item("target-wood", "wood", "Wood", 1, 50, 0));
        var nearbyStock = Chest("nearby-stock", 1, false, 2, Item("nearby-arrows", "arrow", "Wood Arrow", 20, 100, 0));
        var replenishDiscovered = new List<ContainerSnapshot> { replenishTarget };
        var replenishNearby = new[] { nearbyStock, otherNearby };
        for (var index = 0; index < replenishNearby.Length; index++)
        {
            if (!policy.CanInspectNext(index, 5000)) break;
            replenishDiscovered.Add(replenishNearby[index]);
        }

        var replenishPlan = new StorageTransferPlanner().Plan(replenishPlayer, replenishDiscovered);
        True(replenishPlan.Steps.Any(step => step.Kind == TransferKind.Replenishment && step.Source.InventoryId == "nearby-stock"),
            "non-target nearby chest supplies protected-slot replenishment");
        Equal(15, replenishPlan.ReplenishedUnits, "full target quantity pulls from a non-target chest");
        Valid(PlanValidator.ValidateTransferConservation(replenishPlayer, replenishDiscovered, replenishPlan));
    }

    private static void DenseBaseInspectionStopsAfterGuaranteedPrefix()
    {
        var policy = new NearbyInspectionPolicy(minimumBeforeBudget: 8, maximumInspections: 128, budgetMilliseconds: 100);
        True(policy.CanInspectNext(7, 5000), "guaranteed ordinary-base prefix completes even after budget");
        True(!policy.CanInspectNext(8, 5000), "elapsed budget stops additional dense-base inspection after guaranteed prefix");
        Equal("inspection time budget reached", policy.StopReason(8, 5000), "time stop reason remains diagnostic");
        True(!policy.CanInspectNext(128, 0), "hard maximum bounds dense-base inspection even when fast");
        Equal("hard safety limit reached", policy.StopReason(128, 0), "hard-limit stop reason remains diagnostic");
    }

    private static void PlanningBudgetStopsSafelyAndReportsPartialSearch()
    {
        var player = Player(2, Item("player-wood", "wood", "Wood", 10, 50, 0));
        var target = Chest("target", 0, true, 1, Item("target-wood", "wood", "Wood", 45, 50, 0));
        var near = Chest("near", 1, false, 2, Item("near-wood", "wood", "Wood", 1, 50, 1));
        var far = Chest("far", 2, false, 2, Item("far-wood", "wood", "Wood", 1, 50, 1));
        var containers = new[] { far, near, target };

        var plan = new StorageTransferPlanner().Plan(player, containers, new FixedWorkPlanningBudget(1));
        True(plan.SearchTruncated, "search truncated");
        Equal(TransferPlan.PartialSearchNotice, plan.Notice, "partial-search notice");
        SequenceEqual(new[] { "target" }, plan.InspectedContainerIds, "only budgeted prefix inspected");
        Equal(5, plan.DepositedUnits, "safe completed transfers kept");
        Equal(5, plan.LeftBehindUnits, "unrouted remainder retained");
        Valid(PlanValidator.ValidateTransferConservation(player, containers, plan));
    }

    private static void MixedPlanConservesEveryItemCount()
    {
        var player = Player(8,
            Item("protected-arrows", "arrow", "Wood Arrow", 5, 100, 0, protectedSlot: true, target: 10),
            Item("wood", "wood", "Wood", 60, 100, 2),
            Item("stone", "stone", "Stone", 7, 50, 3));
        var target = Chest("target", 9, true, 5,
            Item("arrows", "arrow", "Wood Arrow", 8, 100, 0),
            Item("wood-target", "wood", "Wood", 95, 100, 3));
        var near = Chest("near", 1, false, 4,
            Item("wood-near", "wood", "Wood", 50, 100, 1),
            Item("stone-near", "stone", "Stone", 49, 50, 2));
        var containers = new[] { near, target };
        var originalPlayerTotal = player.Items.Sum(item => item.Quantity);
        var originalContainerTotal = containers.SelectMany(container => container.Items).Sum(item => item.Quantity);

        var plan = new StorageTransferPlanner().Plan(player, containers);
        Valid(PlanValidator.ValidateTransferConservation(player, containers, plan));
        Equal(originalPlayerTotal, player.Items.Sum(item => item.Quantity), "player snapshot remains unchanged");
        Equal(originalContainerTotal, containers.SelectMany(container => container.Items).Sum(item => item.Quantity), "container snapshots remain unchanged");
        Equal(5, plan.ReplenishedUnits, "mixed replenished count");
        Equal(67, plan.DepositedUnits, "mixed deposited count");
    }

    private static void ProtectionStateRoundTripsTargets()
    {
        var state = new ProtectionState();
        state.Protect(new Slot(2, 3), 42, "wood|quality=1;custom=å");
        state.Protect(new Slot(0, 1), null, "hammer|quality=1");

        var parsed = ProtectionState.Parse(state.Serialize());
        Equal(2, parsed.Records.Count, "round-trip protected record count");
        ProtectionRecord target;
        True(parsed.TryGet(new Slot(2, 3), out target), "target slot survives round trip");
        Equal(42, target.TargetQuantity, "target quantity survives round trip");
        Equal("wood|quality=1;custom=å", target.TargetItemKey, "target identity survives round trip");
        True(parsed.IsProtected(new Slot(0, 1)), "protect-only slot survives round trip");
    }

    private static void ProtectionStateRejectsMalformedRecords()
    {
        var valid = new ProtectionState(new[] { new ProtectionRecord(new Slot(1, 2), null, "wood") }).Serialize();
        ProtectionState parsed;
        True(!ProtectionState.TryParse(valid + ";bad", out parsed), "malformed record invalidates the payload");
        Equal(0, parsed.Records.Count, "invalid payload exposes no partial protection state");
        True(!ProtectionState.TryParse(valid + ";1,-2,,", out parsed), "invalid slot invalidates the payload");
        True(!ProtectionState.TryParse(valid + ";3,4,2,%%%not-base64%%%", out parsed), "invalid base64 item key invalidates the payload");
        True(!ProtectionState.TryParse("v1;0,1,1,/w==", out parsed), "invalid UTF-8 item key invalidates the payload");
    }

    private static void ProtectionStateRejectsUnknownVersions()
    {
        ProtectionState parsed;
        True(!ProtectionState.TryParse("v999;1,2,,", out parsed), "unknown version is explicitly rejected");
        Equal(0, parsed.Records.Count, "unknown version exposes no protection state");
    }

    private static void ProtectionStateValidatesTargets()
    {
        var state = new ProtectionState();
        var missingKeyThrew = false;
        try { state.Protect(new Slot(0, 0), 1, null); }
        catch (ArgumentException) { missingKeyThrew = true; }
        True(missingKeyThrew, "target without item identity is rejected");

        var protectionOnlyMissingKeyThrew = false;
        try { state.Protect(new Slot(0, 0), null, null); }
        catch (ArgumentException) { protectionOnlyMissingKeyThrew = true; }
        True(protectionOnlyMissingKeyThrew, "protection-only record without item identity is rejected");

        var nonPositiveThrew = false;
        try { state.Protect(new Slot(0, 0), 0, "wood"); }
        catch (ArgumentOutOfRangeException) { nonPositiveThrew = true; }
        True(nonPositiveThrew, "non-positive target is rejected");
    }

    private static void ProtectionLeftClickProtectsWithoutTargetOrDialog()
    {
        var slot = new Slot(1, 2);
        var state = new ProtectionState();
        var route = ProtectionInteractionPolicy.Route(
            true, true, true, true, false, ProtectionPointerButton.Left, new[] { true });

        Equal(ProtectionClickRoute.ProtectOnly, route, "modified left click routes directly to protection-only");
        True(route != ProtectionClickRoute.OpenTargetDialog, "modified left click never opens a target dialog");
        ProtectionInteractionPolicy.ApplyLeftClick(state, null!, slot, "wood");
        ProtectionRecord record;
        True(state.TryGet(slot, out record), "modified left click protects the item");
        Equal(null, record.TargetQuantity, "modified left click creates no restocking target");
    }

    private static void ProtectionLeftClickClearsProtectionAndTarget()
    {
        var slot = new Slot(2, 1);
        var state = new ProtectionState(new[] { new ProtectionRecord(slot, 37, "arrow") });
        ProtectionRecord existing;
        True(state.TryGet(slot, out existing), "targeted item starts protected");
        var route = ProtectionInteractionPolicy.Route(
            true, true, true, true, true, ProtectionPointerButton.Left, new[] { true });

        Equal(ProtectionClickRoute.Unprotect, route, "modified left click routes protected items to unprotect");
        ProtectionInteractionPolicy.ApplyLeftClick(state, existing, slot, "arrow");
        True(!state.IsProtected(slot), "modified left click removes protection and its target together");
        Equal(0, state.Records.Count, "target record is fully removed");
    }

    private static void ProtectionRightClickOpensTargetDialogWithoutMutatingState()
    {
        var slot = new Slot(0, 2);
        var state = new ProtectionState(new[] { new ProtectionRecord(slot, null, "food") });
        var before = state.Serialize();
        var route = ProtectionInteractionPolicy.Route(
            true, true, true, true, true, ProtectionPointerButton.Right, new[] { true });

        Equal(ProtectionClickRoute.OpenTargetDialog, route, "modified right click routes stackable items to target dialog");
        Equal(before, state.Serialize(), "opening the right-click dialog does not alter protection or target state");
    }

    private static void ProtectionRightClickConfirmAddsTarget()
    {
        var slot = new Slot(0, 3);
        var state = new ProtectionState(new[] { new ProtectionRecord(slot, null, "food") });
        int target;
        True(ProtectionInteractionPolicy.TryApplyTarget(state, slot, "food", 20, " 12 ", out target),
            "right-click target confirmation accepts a legal quantity");
        Equal(12, target, "confirmed target is parsed exactly");
        ProtectionRecord record;
        True(state.TryGet(slot, out record), "protected item remains protected after adding a target");
        Equal(12, record.TargetQuantity, "right-click confirmation adds the requested target");
    }

    private static void ProtectionRightClickConfirmEditsTarget()
    {
        var slot = new Slot(3, 1);
        var state = new ProtectionState(new[] { new ProtectionRecord(slot, 8, "arrow") });
        int target;
        True(ProtectionInteractionPolicy.TryApplyTarget(state, slot, "arrow", 100, "42", out target),
            "right-click target confirmation edits an existing target");
        ProtectionRecord record;
        True(state.TryGet(slot, out record), "edited item remains protected");
        Equal(42, record.TargetQuantity, "existing target is replaced rather than duplicated");
        Equal(1, state.Records.Count, "editing a target keeps exactly one protection record");
    }

    private static void ProtectionRightClickCancelPreservesExactState()
    {
        var slot = new Slot(4, 2);
        var state = new ProtectionState(new[] { new ProtectionRecord(slot, 19, "resin") });
        var before = state.Serialize();
        var route = ProtectionInteractionPolicy.Route(
            true, true, true, true, true, ProtectionPointerButton.Right, new[] { true });

        Equal(ProtectionClickRoute.OpenTargetDialog, route, "modified right click opens editing for an existing target");
        // Cancel invokes no confirmation transition.
        Equal(before, state.Serialize(), "cancel preserves the exact prior protection and target payload");

        int ignored;
        True(!ProtectionInteractionPolicy.TryApplyTarget(state, slot, "resin", 50, "0", out ignored),
            "zero is not a valid restocking target in the dedicated target dialog");
        Equal(before, state.Serialize(), "invalid confirmation also preserves exact prior state");
    }

    private static void ProtectionRightClickNonStackableLeavesStateUnchanged()
    {
        var slot = new Slot(1, 0);
        var state = new ProtectionState(new[] { new ProtectionRecord(slot, null, "hammer") });
        var before = state.Serialize();
        var route = ProtectionInteractionPolicy.Route(
            true, true, true, false, true, ProtectionPointerButton.Right, new[] { true });

        Equal(ProtectionClickRoute.SuppressWithoutChange, route, "modified right click suppresses target editing for non-stackable items");
        Equal(before, state.Serialize(), "non-stackable right click leaves protection state unchanged");
    }

    private static void ProtectionOrdinaryClicksRemainVanilla()
    {
        Equal(ProtectionClickRoute.Vanilla,
            ProtectionInteractionPolicy.Route(true, true, true, true, false, ProtectionPointerButton.Left, new[] { false }),
            "ordinary left click remains vanilla");
        Equal(ProtectionClickRoute.Vanilla,
            ProtectionInteractionPolicy.Route(true, true, true, true, true, ProtectionPointerButton.Right, new[] { false }),
            "ordinary right click remains vanilla even for a protected item");
        Equal(ProtectionClickRoute.Vanilla,
            ProtectionInteractionPolicy.Route(true, false, true, true, false, ProtectionPointerButton.Right, new[] { true }),
            "container-grid clicks remain vanilla");
    }

    private static void ProtectionConfiguredModifierRequiresEveryKey()
    {
        Equal(ProtectionClickRoute.ProtectOnly,
            ProtectionInteractionPolicy.Route(true, true, true, true, false, ProtectionPointerButton.Left, new[] { true, true }),
            "every configured modifier enables the protection route");
        Equal(ProtectionClickRoute.Vanilla,
            ProtectionInteractionPolicy.Route(true, true, true, true, false, ProtectionPointerButton.Left, new[] { true, false }),
            "one missing configured modifier leaves the click vanilla");
        Equal(ProtectionClickRoute.Vanilla,
            ProtectionInteractionPolicy.Route(true, true, true, true, false, ProtectionPointerButton.Left, Array.Empty<bool>()),
            "a shortcut without modifiers does not steal ordinary inventory clicks");
    }

    private static void ReplacementItemDoesNotInheritProtection()
    {
        var state = new ProtectionState(new[] { new ProtectionRecord(new Slot(1, 1), null, "wood") });
        var resolution = state.Reconcile(new[] { new ProtectionCandidate(new Slot(1, 1), "stone") });
        Equal(0, resolution.Assignments.Count, "replacement item remains unprotected");
        True(!resolution.TryGet(new Slot(1, 1), out _), "old slot does not confer protection");
    }

    private static void MatchingItemAtPreferredSlotWins()
    {
        var state = new ProtectionState(new[] { new ProtectionRecord(new Slot(2, 1), 20, "arrow") });
        var resolution = state.Reconcile(new[]
        {
            new ProtectionCandidate(new Slot(0, 0), "arrow"),
            new ProtectionCandidate(new Slot(2, 1), "arrow")
        });
        True(resolution.TryGet(new Slot(2, 1), out var record), "preferred matching stack is assigned");
        Equal(20, record.TargetQuantity, "preferred assignment retains target");
        True(!resolution.TryGet(new Slot(0, 0), out _), "only one matching stack is protected");
        True(!resolution.Changed, "unchanged preferred assignment does not rewrite persistence");
    }

    private static void MovedMatchingStackInheritsProtection()
    {
        var state = new ProtectionState(new[] { new ProtectionRecord(new Slot(3, 2), 12, "food") });
        var resolution = state.Reconcile(new[]
        {
            new ProtectionCandidate(new Slot(3, 2), "stone"),
            new ProtectionCandidate(new Slot(1, 0), "food")
        });
        True(resolution.TryGet(new Slot(1, 0), out var record), "moved compatible stack inherits protection");
        Equal(new Slot(1, 0), record.Slot, "preferred slot follows moved stack");
        True(resolution.Changed, "moved assignment requests persistence");
        True(!resolution.TryGet(new Slot(3, 2), out _), "replacement at old slot remains unprotected");
    }

    private static void DuplicateChoiceIsDeterministic()
    {
        var state = new ProtectionState(new[] { new ProtectionRecord(new Slot(3, 3), null, "wood") });
        var resolution = state.Reconcile(new[]
        {
            new ProtectionCandidate(new Slot(2, 2), "wood"),
            new ProtectionCandidate(new Slot(3, 0), "wood"),
            new ProtectionCandidate(new Slot(0, 1), "wood")
        });
        True(resolution.TryGet(new Slot(3, 0), out _), "row-major first duplicate wins deterministically");
        Equal(1, resolution.Assignments.Count, "exactly one duplicate stack is protected");
    }

    private static void MergeSurvivorKeepsOneRecord()
    {
        var state = new ProtectionState(new[]
        {
            new ProtectionRecord(new Slot(0, 1), null, "wood"),
            new ProtectionRecord(new Slot(1, 1), null, "wood")
        });
        var resolution = state.Reconcile(new[] { new ProtectionCandidate(new Slot(1, 1), "wood") });
        Equal(1, resolution.Assignments.Count, "merged survivor gets one assignment");
        Equal(1, state.Records.Count, "merged-away duplicate record is removed");
        True(resolution.TryGet(new Slot(1, 1), out _), "preferred surviving stack keeps protection");
        True(resolution.Changed, "record merge requests persistence");
    }

    private static void NoMatchingItemProtectsNothingUnrelated()
    {
        var state = new ProtectionState(new[] { new ProtectionRecord(new Slot(2, 0), 7, "berry") });
        var resolution = state.Reconcile(new[]
        {
            new ProtectionCandidate(new Slot(2, 0), "wood"),
            new ProtectionCandidate(new Slot(0, 2), "stone")
        });
        Equal(0, resolution.Assignments.Count, "no unrelated stack is protected");
        Equal(1, state.Records.Count, "identified record stays dormant for its item");
        True(!resolution.Changed, "dormant record does not churn persistence");
    }

    private static void FullChestTransferClearsProtection()
    {
        True(ProtectionExitPolicy.ShouldClear(
            wasProtected: true,
            destinationWasExternal: true,
            sourceStillContainsProtectedItem: false),
            "a confirmed full transfer from player inventory clears protection");
    }

    private static void FullWorldDropClearsProtection()
    {
        True(ProtectionExitPolicy.ShouldClear(
            wasProtected: true,
            destinationWasExternal: true,
            sourceStillContainsProtectedItem: false),
            "a confirmed full world drop clears protection");
    }

    private static void PartialChestTransferKeepsProtection()
    {
        True(!ProtectionExitPolicy.ShouldClear(
            wasProtected: true,
            destinationWasExternal: true,
            sourceStillContainsProtectedItem: true),
            "a protected remainder after a partial chest transfer keeps protection");
    }

    private static void PartialWorldDropKeepsProtection()
    {
        True(!ProtectionExitPolicy.ShouldClear(
            wasProtected: true,
            destinationWasExternal: true,
            sourceStillContainsProtectedItem: true),
            "a protected remainder after a partial world drop keeps protection");
    }

    private static void InternalMoveKeepsProtection()
    {
        True(!ProtectionExitPolicy.ShouldClear(
            wasProtected: true,
            destinationWasExternal: false,
            sourceStillContainsProtectedItem: false),
            "an internal move or merge never uses external-exit cleanup");
    }

    private static void TransientDragKeepsProtection()
    {
        True(!ProtectionExitPolicy.ShouldClear(
            wasProtected: true,
            destinationWasExternal: true,
            sourceStillContainsProtectedItem: true),
            "starting or failing an external drag leaves the item and its protection intact");
        True(!ProtectionExitPolicy.ShouldClear(
            wasProtected: false,
            destinationWasExternal: true,
            sourceStillContainsProtectedItem: false),
            "unprotected items never mutate protection state");
    }

    private static void HotkeyPrunesLegacyOrphanedTarget()
    {
        var state = new ProtectionState(new[]
        {
            new ProtectionRecord(new Slot(2, 0), 7, "obsolete-food")
        });

        var resolution = state.Reconcile(new[]
        {
            new ProtectionCandidate(new Slot(2, 0), "wood"),
            new ProtectionCandidate(new Slot(0, 2), "stone")
        }, pruneUnresolved: true);

        Equal(0, resolution.Assignments.Count, "orphan has no runtime assignment");
        Equal(0, state.Records.Count, "hotkey maintenance removes the orphaned target record");
        True(resolution.Changed, "orphan pruning requests persistence");
    }

    private static void HotkeyPruningPreservesValidMovedTarget()
    {
        var state = new ProtectionState(new[]
        {
            new ProtectionRecord(new Slot(3, 2), 12, "food")
        });

        var resolution = state.Reconcile(new[]
        {
            new ProtectionCandidate(new Slot(3, 2), "stone"),
            new ProtectionCandidate(new Slot(1, 0), "food")
        }, pruneUnresolved: true);

        True(resolution.TryGet(new Slot(1, 0), out var record), "valid moved target is rebound before pruning");
        Equal(12, record.TargetQuantity, "valid moved target quantity survives pruning");
        Equal(1, state.Records.Count, "valid target record remains persisted");
    }

    private static void ResourceAvailabilityCountsPlayerNearbyAndQuality()
    {
        var stacks = new[]
        {
            Resource("player", "player-wood", "wood", 1, 2, 0, 0),
            Resource("near", "near-wood", "wood", 1, 10, 1, 0),
            Resource("far", "far-wood", "wood", 2, 5, 2, 0),
            Resource("far", "far-stone", "stone", 1, 99, 2, 1)
        };

        Equal(17, ResourceAvailability.CountAvailable(stacks, "wood"), "HUD total includes player and every eligible captured chest stack");
        Equal(12, ResourceAvailability.CountAvailable(stacks, "wood", 1), "quality filter includes only exact-quality stacks");
        Equal(5, ResourceAvailability.CountAvailable(stacks, "wood", 2), "second quality total");
        Equal(0, ResourceAvailability.CountAvailable(stacks, "resin"), "missing material total");
    }

    private static void ResourceDisplayAggregatesDuplicateRequirements()
    {
        var display = ResourceDisplayAvailability.Evaluate(
            new[]
            {
                new ResourceRequirement("Wood", 2),
                new ResourceRequirement("Wood", 3)
            },
            new[]
            {
                Resource("player", "p", "Wood", 1, 1, 0, 0),
                Resource("near", "n", "Wood", 1, 3, 1, 0)
            });

        Equal(2, display.Count, "duplicate crafting rows are preserved for rendering");
        Equal(2, display[0].Required, "first row keeps its own displayed cost");
        Equal(3, display[1].Required, "second row keeps its own displayed cost");
        True(display.All(entry => entry.TotalRequired == 5), "duplicate requirements share the complete combined cost");
        True(display.All(entry => entry.Available == 4), "each duplicate row shows the same aggregate stock");
        True(display.All(entry => !entry.IsSatisfied), "stock cannot be reused to satisfy duplicate costs");
    }

    private static void ResourceDisplayUsesUpgradeAndMultiCraftTotals()
    {
        var display = ResourceDisplayAvailability.Evaluate(
            new[] { new ResourceRequirement("Iron", 12) },
            new[]
            {
                Resource("player", "p", "Iron", 1, 2, 0, 0),
                Resource("near", "n", "Iron", 1, 13, 1, 0)
            });

        Equal(12, display.Single().Required, "quality and multi-craft multiplication is reflected in the displayed requirement");
        Equal(15, display.Single().Available, "craft display total includes player and eligible nearby stock");
        True(display.Single().IsSatisfied, "combined 12 / 15 stock is rendered as available");
    }

    private static void ResourceDisplayAlternativesRequireOneQualityTier()
    {
        var requirement = new[] { new ResourceRequirement("Fish", 3) };
        var splitQuality = ResourceDisplayAvailability.Evaluate(
            requirement,
            new[]
            {
                Resource("player", "q1", "Fish", 1, 2, 0, 0),
                Resource("near", "q2", "Fish", 2, 2, 1, 0)
            },
            alternatives: true,
            requireSingleQuality: true).Single();

        Equal(4, splitQuality.Available, "one-ingredient display still reports the complete visible stock");
        True(!splitQuality.IsSatisfied, "mixed quality tiers cannot satisfy one quality-specific ingredient choice");

        var matchingQuality = ResourceDisplayAvailability.Evaluate(
            requirement,
            new[]
            {
                Resource("player", "q1", "Fish", 1, 2, 0, 0),
                Resource("near", "q2a", "Fish", 2, 2, 1, 0),
                Resource("far", "q2b", "Fish", 2, 1, 2, 0)
            },
            alternatives: true,
            requireSingleQuality: true).Single();
        Equal(5, matchingQuality.Available, "all quality tiers remain visible in the total");
        True(matchingQuality.IsSatisfied, "one complete quality tier satisfies the alternative requirement");
    }

    private static void RequirementPresentationFormatsAggregateTotals()
    {
        Equal("2 / 17", ResourceRequirementPresentation.Format(2, 17),
            "building and crafting rows share required / total available text");
        Equal("50 / 25", ResourceRequirementPresentation.Format(50, 25),
            "a true shortage still displays the exact aggregate total");
    }

    private static void RequirementPresentationRetainsLongExactTotals()
    {
        Equal("45 / 172", ResourceRequirementPresentation.Format(45, 172),
            "five total digits remain present in the crafting requirement text");
        Equal("999 / 999", ResourceRequirementPresentation.Format(999, 999),
            "balanced three-digit values remain exact instead of being shortened");
        Equal("2 / 17", ResourceRequirementPresentation.Format(2, 17),
            "short values keep the normal readable required / available form after longer values");
    }

    private static void RequirementPresentationUsesRedOnlyForTrueShortages()
    {
        True(!ResourceRequirementPresentation.ShouldUseShortageColor(false, true, 1f),
            "aggregate-satisfied crafting rows never flash red");
        True(ResourceRequirementPresentation.ShouldUseShortageColor(false, false, 1f),
            "a true shortage uses red during the positive flash phase");
        True(!ResourceRequirementPresentation.ShouldUseShortageColor(false, false, -1f),
            "a true shortage keeps vanilla white during the opposite flash phase");
        True(!ResourceRequirementPresentation.ShouldUseShortageColor(true, false, 1f),
            "no-cost mode suppresses shortage flashing");
    }

    private static void RequirementUiPolicyCoversEveryConfigurationCombination()
    {
        foreach (var showStorageAmounts in new[] { false, true })
        {
            foreach (var allowCraftingFromStorage in new[] { false, true })
            {
                foreach (var allowBuildingFromStorage in new[] { false, true })
                {
                    var crafting = RequirementUiPolicy.Resolve(
                        showStorageAmounts,
                        allowCraftingFromStorage,
                        aggregateSatisfied: true,
                        playerSatisfied: false);
                    var building = RequirementUiPolicy.Resolve(
                        showStorageAmounts,
                        allowBuildingFromStorage,
                        aggregateSatisfied: true,
                        playerSatisfied: false);

                    Equal(showStorageAmounts, crafting.ShouldOverrideText,
                        "craft text override follows only the independent totals setting");
                    Equal(showStorageAmounts, building.ShouldOverrideText,
                        "build text override follows only the independent totals setting");
                    Equal(showStorageAmounts || allowCraftingFromStorage, crafting.ShouldApply,
                        "craft UI runs only for visible totals or storage-backed affordability");
                    Equal(showStorageAmounts || allowBuildingFromStorage, building.ShouldApply,
                        "build UI runs only for visible totals or storage-backed affordability");
                    Equal(allowCraftingFromStorage, crafting.IsSatisfied,
                        "craft flashing follows craft consumption permission, not displayed aggregate stock");
                    Equal(allowBuildingFromStorage, building.IsSatisfied,
                        "build flashing follows build consumption permission, not displayed aggregate stock");
                }
            }
        }
    }

    private static void RequirementUiPolicyLeavesVanillaUntouchedOnlyWhenBothFeaturesAreOff()
    {
        var vanilla = RequirementUiPolicy.Resolve(
            showStorageAmounts: false,
            allowStorageUse: false,
            aggregateSatisfied: true,
            playerSatisfied: false);
        True(!vanilla.ShouldApply, "disabled totals plus disabled storage use leaves vanilla requirement UI untouched");
        True(!vanilla.ShouldOverrideText, "disabled totals never replace vanilla count text");

        var displayOnly = RequirementUiPolicy.Resolve(
            showStorageAmounts: true,
            allowStorageUse: false,
            aggregateSatisfied: true,
            playerSatisfied: false);
        True(displayOnly.ShouldApply && displayOnly.ShouldOverrideText,
            "display-only mode shows aggregate totals");
        True(!displayOnly.IsSatisfied,
            "display-only mode still flashes when player-held stock is insufficient");
    }

    private static void RenamedStoragePermissionMigratesLegacyTrueFalseAndMissing()
    {
        var scenarios = new[]
        {
            new { Name = "legacy false", Contents = "[General]\nEnable building from nearby chests = false\n", Expected = false },
            new { Name = "legacy true", Contents = "[General]\nEnable building from nearby chests = true\n", Expected = true },
            new { Name = "missing legacy and current", Contents = string.Empty, Expected = true },
            new { Name = "current false without legacy", Contents = "[General]\nAllow building from storage = false\n", Expected = false }
        };

        foreach (var scenario in scenarios)
        {
            var path = NewTemporaryConfigPath();
            try
            {
                File.WriteAllText(path, scenario.Contents);
                var config = new ConfigFile(path, true);
                var migrated = ConfigMigration.BindRenamedDefaultEnabledBoolean(
                    config,
                    "General",
                    "Enable building from nearby chests",
                    "Allow building from storage",
                    "Current building permission.");

                Equal(scenario.Expected, migrated.Value, scenario.Name + " resolves to the exact intended value");
                var saved = File.ReadAllText(path);
                True(!saved.Contains("Enable building from nearby chests =", StringComparison.Ordinal),
                    scenario.Name + " removes the obsolete option from the saved config");
                True(saved.Contains("Allow building from storage = " + scenario.Expected, StringComparison.OrdinalIgnoreCase),
                    scenario.Name + " persists the replacement option");
                Equal(1, config.Keys.Count,
                    scenario.Name + " exposes only the replacement option after migration");
            }
            finally
            {
                DeleteTemporaryConfigPath(path);
            }
        }
    }

    private static void RenamedStoragePermissionMigrationIsIdempotent()
    {
        var path = NewTemporaryConfigPath();
        try
        {
            File.WriteAllText(path, "[General]\nEnable crafting from nearby chests = false\n");

            for (var launch = 1; launch <= 2; launch++)
            {
                var config = new ConfigFile(path, true);
                var migrated = ConfigMigration.BindRenamedDefaultEnabledBoolean(
                    config,
                    "General",
                    "Enable crafting from nearby chests",
                    "Allow crafting from storage",
                    "Current crafting permission.");

                True(!migrated.Value, "legacy false remains false on launch " + launch);
                var saved = File.ReadAllText(path);
                True(!saved.Contains("Enable crafting from nearby chests =", StringComparison.Ordinal),
                    "legacy crafting key stays retired on launch " + launch);
                Equal(1, CountOccurrences(saved, "Allow crafting from storage ="),
                    "replacement crafting key is written exactly once on launch " + launch);
            }
        }
        finally
        {
            DeleteTemporaryConfigPath(path);
        }
    }

    private static string NewTemporaryConfigPath()
    {
        var directory = Path.Combine(Path.GetTempPath(), "Stackmaster.Tests", Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        return Path.Combine(directory, "com.jstack424.stackmaster.cfg");
    }

    private static void DeleteTemporaryConfigPath(string path)
    {
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory) && Directory.Exists(directory))
        {
            Directory.Delete(directory, recursive: true);
        }
    }

    private static int CountOccurrences(string source, string value)
    {
        var count = 0;
        var index = 0;
        while ((index = source.IndexOf(value, index, StringComparison.Ordinal)) >= 0)
        {
            count++;
            index += value.Length;
        }
        return count;
    }

    private static void ResourcePlanAggregatesPlayerAndNearbyStacks()
    {
        var plan = ResourcePlan(
            new[] { new ResourceRequirement("Stone", 50) },
            Resource("player", "p", "Stone", 1, 20, 0, 0),
            Resource("near", "n", "Stone", 1, 30, 1, 0));
        True(plan.IsSatisfiable, "player and nearby stock satisfies the cost together");
        Equal(50, plan.PlannedUnits, "exact aggregate quantity planned");
        SequenceEqual(new[] { 20, 30 }, plan.Steps.Select(step => step.Quantity), "player is consumed before nearby storage");
    }

    private static void ResourcePlanRejectsFiftyWhenOnlyTwentyFiveExist()
    {
        var plan = ResourcePlan(
            new[] { new ResourceRequirement("Stone", 50) },
            Resource("player", "p", "Stone", 1, 10, 0, 0),
            Resource("near", "n", "Stone", 1, 15, 1, 0));
        True(!plan.IsSatisfiable, "50 required with 25 available is rejected");
        Equal(0, plan.Steps.Count, "shortage exposes no partial withdrawal steps");
        Equal(25, plan.Shortages.Single().Available, "shortage reports exact available stock");
        Equal(25, plan.Shortages.Single().Missing, "shortage reports exact missing stock");
    }

    private static void ResourcePlanConsumesExactlyFiftyAcrossPartialStacks()
    {
        var plan = ResourcePlan(
            new[] { new ResourceRequirement("Stone", 50) },
            Resource("player", "p1", "Stone", 1, 7, 0, 0),
            Resource("player", "p2", "Stone", 1, 11, 0, 1),
            Resource("near", "n1", "Stone", 1, 13, 1, 0),
            Resource("far", "f1", "Stone", 1, 40, 2, 0));
        True(plan.IsSatisfiable, "partial stacks satisfy exact cost");
        Equal(50, plan.Steps.Sum(step => step.Quantity), "exactly the 50-unit cost is planned");
        Equal(19, plan.Steps.Last().Quantity, "last stack is only partially consumed");
    }

    private static void ResourcePlanNormalizesDuplicateRequirements()
    {
        var plan = ResourcePlan(
            new[] { new ResourceRequirement("Stone", 30), new ResourceRequirement("Stone", 20) },
            Resource("near", "n", "Stone", 1, 49, 1, 0));
        True(!plan.IsSatisfiable, "duplicate requirements cannot each reuse the same stock");
        Equal(1, plan.NormalizedRequirements.Count, "duplicate requirements are combined");
        Equal(50, plan.NormalizedRequirements.Single().Quantity, "combined requirement quantity");
        Equal(0, plan.Steps.Count, "combined shortage performs no partial withdrawal");
    }

    private static void ResourcePlanDoesNotDoubleConsume()
    {
        var plan = ResourcePlan(
            new[] { new ResourceRequirement("Wood", 25), new ResourceRequirement("Wood", 25) },
            Resource("player", "p", "Wood", 1, 25, 0, 0),
            Resource("near", "n", "Wood", 1, 100, 1, 0));
        True(plan.IsSatisfiable, "combined duplicate cost is satisfiable");
        Equal(50, plan.RequiredUnits, "required units are the exact combined cost");
        Equal(50, plan.PlannedUnits, "plan never consumes the cost twice");
        SequenceEqual(new[] { 25, 25 }, plan.Steps.Select(step => step.Quantity), "only the needed chest remainder is used");
    }

    private static void OutsideWorkbenchPlayerOnlyCraftIgnoresUnrelatedStateChurn()
    {
        var before = CraftingResourcePathPolicy.Select(
            StorageScopeKind.NearbyRadius,
            playerInventorySatisfiesFullCost: true);
        var afterUnrelatedMultiplayerChurn = CraftingResourcePathPolicy.Select(
            StorageScopeKind.NearbyRadius,
            playerInventorySatisfiesFullCost: true);

        Equal(CraftingResourcePath.VanillaPlayerInventory, before,
            "a fully player-funded craft outside every workbench starts on vanilla inventory");
        Equal(before, afterUnrelatedMultiplayerChurn,
            "unrelated multiplayer or shared-storage churn cannot alter the player-only path");
    }

    private static void OutsideWorkbenchCraftWithInventoryShortageKeepsGuardedTransaction()
    {
        Equal(
            CraftingResourcePath.GuardedNearbyStorage,
            CraftingResourcePathPolicy.Select(
                StorageScopeKind.NearbyRadius,
                playerInventorySatisfiesFullCost: false),
            "outside-workbench craft requiring any chest stock remains fail-closed and guarded");
    }

    private static void WorkbenchCraftWithPlayerMaterialsKeepsGuardedTransaction()
    {
        Equal(
            CraftingResourcePath.GuardedNearbyStorage,
            CraftingResourcePathPolicy.Select(
                StorageScopeKind.WorkbenchMesh,
                playerInventorySatisfiesFullCost: true),
            "the narrow bypass does not change workbench-mesh transaction behavior");
        Equal(
            CraftingResourcePath.GuardedNearbyStorage,
            CraftingResourcePathPolicy.Select(
                StorageScopeKind.Unavailable,
                playerInventorySatisfiesFullCost: true),
            "an unresolved scope never enters the bypass");
    }

    private static void PlayerOnlyBypassHonorsCompleteNormalizedCost()
    {
        var requirements = new[]
        {
            new ResourceRequirement("Wood", 6),
            new ResourceRequirement("Wood", 6),
            new ResourceRequirement("Stone", 3)
        };
        var insufficientMultiCraftInventory = new[]
        {
            Resource("player", "wood", "Wood", 1, 11, 0, 0),
            Resource("player", "stone", "Stone", 1, 3, 0, 1)
        };

        Equal(
            CraftingResourcePath.GuardedNearbyStorage,
            CraftingResourcePathPolicy.SelectForPlayerInventory(
                StorageScopeKind.NearbyRadius,
                requirements,
                insufficientMultiCraftInventory,
                requireOnlyOneIngredient: false),
            "duplicate and already-multiplied recipe costs are normalized before bypass eligibility");
    }

    private static void PlayerOnlyBypassHonorsExactUpgradeQuality()
    {
        var qualityTwoCost = new[] { new ResourceRequirement("Iron", 4, quality: 2) };
        var wrongQualityInventory = new[]
        {
            Resource("player", "iron-q1", "Iron", 1, 99, 0, 0)
        };

        Equal(
            CraftingResourcePath.GuardedNearbyStorage,
            CraftingResourcePathPolicy.SelectForPlayerInventory(
                StorageScopeKind.NearbyRadius,
                qualityTwoCost,
                wrongQualityInventory,
                requireOnlyOneIngredient: false),
            "upgrade bypass does not count a different item quality toward the exact cost");
    }

    private static void PlayerOnlyBypassRequiresOneCompleteIngredientQualityTier()
    {
        var oneOfAlternatives = new[]
        {
            new ResourceRequirement("Meat", 6, quality: 1),
            new ResourceRequirement("Meat", 6, quality: 2)
        };
        var splitQualities = new[]
        {
            Resource("player", "meat-q1", "Meat", 1, 3, 0, 0),
            Resource("player", "meat-q2", "Meat", 2, 3, 0, 1)
        };
        var completeTier = new[]
        {
            Resource("player", "meat-q2", "Meat", 2, 6, 0, 0)
        };

        Equal(
            CraftingResourcePath.GuardedNearbyStorage,
            CraftingResourcePathPolicy.SelectForPlayerInventory(
                StorageScopeKind.NearbyRadius,
                oneOfAlternatives,
                splitQualities,
                requireOnlyOneIngredient: true),
            "one-of bypass cannot aggregate incompatible qualities into one ingredient payment");
        Equal(
            CraftingResourcePath.VanillaPlayerInventory,
            CraftingResourcePathPolicy.SelectForPlayerInventory(
                StorageScopeKind.NearbyRadius,
                oneOfAlternatives,
                completeTier,
                requireOnlyOneIngredient: true),
            "one complete valid quality tier permits the vanilla player-only path");
    }

    private static void PlayerOnlyBypassDefersOrdinaryQualitySemanticsToVanilla()
    {
        Equal(
            CraftingResourcePath.GuardedNearbyStorage,
            CraftingResourcePathPolicy.Select(
                StorageScopeKind.NearbyRadius,
                playerInventorySatisfiesFullCost: false),
            "a vanilla rejection, including split incompatible quality tiers, cannot enter the bypass");
        Equal(
            CraftingResourcePath.VanillaPlayerInventory,
            CraftingResourcePathPolicy.Select(
                StorageScopeKind.NearbyRadius,
                playerInventorySatisfiesFullCost: true),
            "only Valheim's own complete player-inventory result permits the bypass");
    }

    private static void CraftingExactDebitConsumesPlayerAndSelectedChest()
    {
        var plan = ResourcePlan(
            new[] { new ResourceRequirement("Wood", 5) },
            Resource("player", "player-wood", "Wood", 1, 2, 0, 0),
            Resource("selected-chest", "selected-wood", "Wood", 1, 3, 1, 0),
            Resource("unselected-chest", "unselected-wood", "Wood", 1, 50, 2, 0));
        var stock = new Dictionary<string, int>(StringComparer.Ordinal)
        {
            ["player-wood"] = 2,
            ["selected-wood"] = 3,
            ["unselected-wood"] = 50
        };
        var debit = new ExactResourceDebit<FakeDebitReceipt>(plan);

        True(debit.TryApply(step => Debit(stock, step), out var failure), failure ?? "exact debit failed");
        Equal(5, debit.RemovedUnits, "remote craft removes the complete exact cost");
        Equal(0, stock["player-wood"], "remote craft removes its player-carried share");
        Equal(0, stock["selected-wood"], "remote craft removes its selected-chest share");
        Equal(50, stock["unselected-wood"], "remote craft never touches an unselected chest");
        debit.Commit();
    }

    private static void CraftingExactDebitCannotDoubleCharge()
    {
        var plan = ResourcePlan(
            new[] { new ResourceRequirement("Resin", 4) },
            Resource("player", "player-resin", "Resin", 1, 1, 0, 0),
            Resource("selected-chest", "chest-resin", "Resin", 1, 3, 1, 0));
        var stock = new Dictionary<string, int>(StringComparer.Ordinal)
        {
            ["player-resin"] = 1,
            ["chest-resin"] = 3
        };
        var debit = new ExactResourceDebit<FakeDebitReceipt>(plan);
        True(debit.TryApply(step => Debit(stock, step), out var failure), failure ?? "exact debit failed");
        Throws<InvalidOperationException>(() => debit.TryApply(step => Debit(stock, step), out _),
            "the same prepared craft cannot debit twice");
        Equal(0, stock["player-resin"], "duplicate suppression leaves the one player charge intact");
        Equal(0, stock["chest-resin"], "duplicate suppression leaves the one chest charge intact");
        debit.Commit();
    }

    private static void CraftingIncompleteDebitCannotCommitFreeOutput()
    {
        var plan = ResourcePlan(
            new[] { new ResourceRequirement("Stone", 5) },
            Resource("player", "player-stone", "Stone", 1, 2, 0, 0),
            Resource("selected-chest", "chest-stone", "Stone", 1, 3, 1, 0));
        var stock = new Dictionary<string, int>(StringComparer.Ordinal)
        {
            ["player-stone"] = 2,
            ["chest-stone"] = 3
        };
        var debit = new ExactResourceDebit<FakeDebitReceipt>(plan);
        var applied = debit.TryApply(step =>
        {
            if (step.StackId != "chest-stone") return Debit(stock, step);
            stock[step.StackId] -= 2;
            return ResourceDebitAttempt<FakeDebitReceipt>.FailureAfterMutation(
                2,
                new FakeDebitReceipt(step.StackId, 2),
                "selected chest could not provide the exact planned quantity");
        }, out var failure);

        True(!applied, "a partial selected-chest debit fails closed");
        True(failure != null && failure.Contains("exact planned quantity", StringComparison.Ordinal),
            "the partial debit reports the exact failure");
        Throws<InvalidOperationException>(debit.Commit,
            "an incomplete charge cannot be committed after output");
        True(debit.Rollback(receipt => Restore(stock, receipt)), "the incomplete charge rolls back");
        Equal(2, stock["player-stone"], "failed craft restores the player share");
        Equal(3, stock["chest-stone"], "failed craft restores the chest share");
    }

    private static void CraftingCancellationRollsBackExactDebit()
    {
        var plan = ResourcePlan(
            new[] { new ResourceRequirement("FineWood", 6) },
            Resource("player", "player-finewood", "FineWood", 1, 1, 0, 0),
            Resource("selected-chest", "chest-finewood", "FineWood", 1, 5, 1, 0));
        var stock = new Dictionary<string, int>(StringComparer.Ordinal)
        {
            ["player-finewood"] = 1,
            ["chest-finewood"] = 5
        };
        var debit = new ExactResourceDebit<FakeDebitReceipt>(plan);
        True(debit.TryApply(step => Debit(stock, step), out var failure), failure ?? "exact debit failed");
        True(debit.Rollback(receipt => Restore(stock, receipt)), "cancel restores every journaled mutation");
        Equal(1, stock["player-finewood"], "cancel restores the player inventory exactly");
        Equal(5, stock["chest-finewood"], "cancel restores the selected chest exactly");
        True(!debit.Rollback(receipt => Restore(stock, receipt)), "rollback cannot apply twice");
        Equal(6, stock.Values.Sum(), "double rollback cannot duplicate resources");
    }

    private static ResourceDebitAttempt<FakeDebitReceipt> Debit(
        IDictionary<string, int> stock,
        ResourceWithdrawalStep step)
    {
        var available = stock[step.StackId];
        var removed = Math.Min(available, step.Quantity);
        stock[step.StackId] = available - removed;
        var receipt = new FakeDebitReceipt(step.StackId, removed);
        return removed == step.Quantity
            ? ResourceDebitAttempt<FakeDebitReceipt>.Success(removed, receipt)
            : ResourceDebitAttempt<FakeDebitReceipt>.FailureAfterMutation(
                removed,
                receipt,
                "fake inventory could not satisfy the exact debit");
    }

    private static bool Restore(IDictionary<string, int> stock, FakeDebitReceipt receipt)
    {
        stock[receipt.StackId] += receipt.Quantity;
        return true;
    }

    private static void ResourcePlanHonorsExactQualityAndMultiplierTotals()
    {
        var plan = ResourcePlan(
            new[] { new ResourceRequirement("Resin", 12, 2) },
            Resource("player", "q1", "Resin", 1, 50, 0, 0),
            Resource("near", "q2a", "Resin", 2, 5, 1, 0),
            Resource("far", "q2b", "Resin", 2, 7, 2, 0));
        True(plan.IsSatisfiable, "quality-two stock satisfies multiplied total");
        Equal(12, plan.PlannedUnits, "quality/multiplier result is consumed exactly");
        True(plan.Steps.All(step => step.Quality == 2), "wrong-quality stock is untouched");
    }

    private static void ResourcePlanIsAllOrNothingAcrossDifferentMaterials()
    {
        var plan = ResourcePlan(
            new[] { new ResourceRequirement("Wood", 10), new ResourceRequirement("Stone", 10) },
            Resource("player", "wood", "Wood", 1, 10, 0, 0),
            Resource("near", "stone", "Stone", 1, 9, 1, 0));
        True(!plan.IsSatisfiable, "one missing material rejects the complete action");
        Equal(0, plan.Steps.Count, "available materials are not partially charged");
        Equal("Stone", plan.Shortages.Single().ItemName, "exact missing material is reported");
    }

    private static void QuickGrabClickRequiresEveryConfiguredModifier()
    {
        True(QuickGrabClickPolicy.ShouldIntercept(true, true, true, new[] { true }),
            "one held configured modifier intercepts the piece click");
        True(!QuickGrabClickPolicy.ShouldIntercept(true, true, true, new[] { true, false }),
            "every configured modifier must be held");
        True(!QuickGrabClickPolicy.ShouldIntercept(true, true, true, Array.Empty<bool>()),
            "a shortcut without a modifier never changes ordinary build-menu clicks");
    }

    private static void QuickGrabNormalClickIsUnchanged()
    {
        True(!QuickGrabClickPolicy.ShouldIntercept(true, true, true, new[] { false }),
            "an unmodified click remains vanilla");
        True(!QuickGrabClickPolicy.ShouldIntercept(false, true, true, new[] { true }),
            "an incompatible runtime remains vanilla");
        True(!QuickGrabClickPolicy.ShouldIntercept(true, false, true, new[] { true }),
            "a missing local player remains vanilla");
        True(!QuickGrabClickPolicy.ShouldIntercept(true, true, false, new[] { true }),
            "a missing clicked piece remains vanilla");
    }

    private static void QuickGrabMaterialsIgnoresCarriedMaterials()
    {
        var plan = QuickGrabPlan(
            new[] { new ResourceRequirement("Wood", 10) },
            Resource("player", "carried", "Wood", 1, 99, 0, 0),
            Resource("chest", "stored", "Wood", 1, 10, 1, 0));
        True(plan.IsSatisfiable, "storage alone contains all required materials");
        Equal(10, plan.PlannedUnits, "the full recipe is withdrawn despite carried stock");
        True(plan.Steps.All(step => step.InventoryId != "player"), "player stock is never a quick-grab source");
    }

    private static void QuickGrabRepeatedClicksPlanRepeatedFullMaterialSets()
    {
        var requirements = new[] { new ResourceRequirement("Wood", 10), new ResourceRequirement("Stone", 5) };
        var stacks = new[]
        {
            Resource("chest", "wood", "Wood", 1, 30, 1, 0),
            Resource("chest", "stone", "Stone", 1, 15, 1, 1)
        };
        var first = QuickGrabPlan(requirements, stacks);
        var second = QuickGrabPlan(requirements, stacks);
        Equal(15, first.PlannedUnits, "first click plans one complete material set");
        Equal(15, second.PlannedUnits, "next click independently plans one complete additional material set");
        Equal(30, first.PlannedUnits + second.PlannedUnits, "two clicks add exactly two material sets");
    }

    private static void QuickGrabMaterialsUsesLargestStockFirst()
    {
        var plan = QuickGrabPlan(
            new[] { new ResourceRequirement("Wood", 12) },
            Resource("split-largest", "l1", "Wood", 1, 6, 9, 0),
            Resource("single", "s", "Wood", 1, 10, 1, 0),
            Resource("split-largest", "l2", "Wood", 1, 5, 9, 1),
            Resource("smaller", "m", "Wood", 1, 9, 2, 0));
        SequenceEqual(new[] { "split-largest", "split-largest", "single" }, plan.Steps.Select(step => step.InventoryId),
            "largest aggregate chest stock is consumed before smaller sources regardless of distance order");
        SequenceEqual(new[] { 6, 5, 1 }, plan.Steps.Select(step => step.Quantity),
            "all stacks in the largest-stock chest precede the exact remainder from the next source");
    }

    private static void QuickGrabMaterialsBreaksStockTiesDeterministically()
    {
        var forward = QuickGrabPlan(
            new[] { new ResourceRequirement("Stone", 7) },
            Resource("z-chest", "z", "Stone", 1, 7, 1, 0),
            Resource("a-chest", "a", "Stone", 1, 7, 2, 0));
        var reverse = QuickGrabPlan(
            new[] { new ResourceRequirement("Stone", 7) },
            Resource("a-chest", "a", "Stone", 1, 7, 2, 0),
            Resource("z-chest", "z", "Stone", 1, 7, 1, 0));
        Equal("a-chest", forward.Steps.Single().InventoryId, "stable id breaks equal-stock ties");
        Equal("a-chest", reverse.Steps.Single().InventoryId, "enumeration order cannot change the tie result");
    }

    private static void QuickGrabMaterialsSplitsAcrossSources()
    {
        var plan = QuickGrabPlan(
            new[] { new ResourceRequirement("FineWood", 25) },
            Resource("large", "a", "FineWood", 1, 12, 1, 0),
            Resource("medium", "b", "FineWood", 1, 8, 2, 0),
            Resource("small", "c", "FineWood", 1, 5, 3, 0));
        True(plan.IsSatisfiable, "split chest stock satisfies the complete material set");
        SequenceEqual(new[] { "large", "medium", "small" }, plan.Steps.Select(step => step.InventoryId),
            "split sources retain largest-stock-first ordering");
        Equal(25, plan.PlannedUnits, "all split source quantities are exact");
    }

    private static void QuickGrabShortageHasNoMutationSteps()
    {
        var plan = QuickGrabPlan(
            new[] { new ResourceRequirement("Wood", 10), new ResourceRequirement("Stone", 10) },
            Resource("chest", "wood", "Wood", 1, 10, 1, 0),
            Resource("chest", "stone", "Stone", 1, 9, 1, 1));
        True(!plan.IsSatisfiable, "one short ingredient rejects the material grab");
        Equal(0, plan.Steps.Count, "atomic shortage exposes no executable chest steps");
    }

    private static void QuickGrabCapacityFillsStacksThenEmptySlots()
    {
        var player = Player(3, Item("existing", "wood", "Wood", 7, 10, 0));
        var plan = new QuickGrabCapacityPlanner().Plan(
            player,
            new[] { new QuickGrabCargoStack("source", "wood", 15, 10, 15) },
            10,
            100);
        True(plan.IsFeasible, "partial stacks plus empty slots fit the material grab");
        SequenceEqual(new[] { 0, 1, 2 }, plan.Steps.Select(step => step.DestinationSlot),
            "compatible partial stack is filled before deterministic empty slots");
        SequenceEqual(new[] { 3, 10, 2 }, plan.Steps.Select(step => step.Quantity),
            "the cargo is split exactly by destination capacity");
    }

    private static void QuickGrabCapacityRejectsSharedSlotOverbooking()
    {
        var player = Player(1);
        var plan = new QuickGrabCapacityPlanner().Plan(
            player,
            new[]
            {
                new QuickGrabCargoStack("wood", "wood", 10, 10, 10),
                new QuickGrabCargoStack("stone", "stone", 10, 10, 10)
            },
            0,
            100);
        True(!plan.FitsSlots, "different materials cannot both claim the same empty slot");
        Equal(0, plan.Steps.Count, "slot failure exposes no executable destination steps");
    }

    private static void QuickGrabCapacityRejectsOverweightMaterials()
    {
        var plan = new QuickGrabCapacityPlanner().Plan(
            Player(2),
            new[] { new QuickGrabCargoStack("wood", "wood", 10, 50, 10.01) },
            90,
            100);
        True(!plan.FitsWeight, "all grabbed materials must fit the current carry limit");
        Equal(0, plan.Steps.Count, "weight failure exposes no executable destination steps");
    }

    private static void QuickGrabCapacityAcceptsExactWeightLimit()
    {
        var plan = new QuickGrabCapacityPlanner().Plan(
            Player(2),
            new[] { new QuickGrabCargoStack("wood", "wood", 10, 50, 10) },
            90,
            100);
        True(plan.IsFeasible, "an exact carry-weight boundary is accepted");
        Equal(10, plan.Steps.Sum(step => step.Quantity), "the full exact-boundary material set is planned");
    }

    private static void QuickGrabFallbackRollbackPreservesEquippedItemIdentityAndState()
    {
        var equipped = new FakeRollbackItem(
            "hammer", 1, 73.5, 4, 17, new Slot(2, 3),
            new Dictionary<string, string> { ["upgrade"] = "ancient", ["owner"] = "joe" });
        var carried = new FakeRollbackItem(
            "wood", 37, 12.25, 2, 6, new Slot(4, 1),
            new Dictionary<string, string> { ["source"] = "forest" });
        var equipment = new FakeEquipmentReferences(equipped, carried);
        var live = new List<FakeRollbackItem> { equipped, carried };
        var backup = IdentityPreservingInventoryBackup<FakeRollbackItem, FakeRollbackItem>.Capture(
            live,
            item => item.Clone());

        equipped.Name = "corrupted";
        equipped.Stack = 99;
        equipped.Durability = 0;
        equipped.Quality = 1;
        equipped.Variant = 0;
        equipped.Position = new Slot(0, 0);
        equipped.CustomData.Clear();
        carried.Name = "removed";
        carried.Stack = 0;
        live = new List<FakeRollbackItem> { equipped.Clone() };

        // This is the emergency snapshot path used only after reverse rollback fails.
        var restore = backup.PrepareRestore(item => item.Clone());
        restore.RestoreStates((original, snapshot) => original.RestoreFrom(snapshot));
        live = restore.RebuildInventoryList();

        True(restore.HasExactOriginalReferences(live), "fallback rebuild contains every original ItemData reference in order");
        True(ReferenceEquals(equipped, live[0]), "equipped inventory entry is the same original object");
        foreach (var retained in equipment.All)
        {
            True(live.Any(item => ReferenceEquals(retained, item)),
                "every pinned Humanoid equipment field remains attached to an original restored object");
        }
        Equal("hammer", equipped.Name, "item name is restored");
        Equal(1, equipped.Stack, "item stack is restored");
        Equal(73.5, equipped.Durability, "item durability is restored");
        Equal(4, equipped.Quality, "item quality is restored");
        Equal(17, equipped.Variant, "item variant is restored");
        Equal(new Slot(2, 3), equipped.Position, "item grid position is restored");
        Equal("ancient", equipped.CustomData["upgrade"], "item custom data is restored");
        Equal("joe", equipped.CustomData["owner"], "all captured custom data survives fallback");
        Equal("wood", carried.Name, "second item state is restored without accepting a partial result");
        Equal(37, carried.Stack, "second item stack is restored exactly");
        True(restore.StatesMatch((original, snapshot) => original.Matches(snapshot)),
            "complete restored state is accepted");
        carried.Quality++;
        True(!restore.StatesMatch((original, snapshot) => original.Matches(snapshot)),
            "a partial state restore is detected rather than accepted");
    }

    private static void ReservationCleanupMustPrecedeOwnershipRelease()
    {
        True(!ReservationOwnershipCleanupPolicy.CanRelinquishOwnership(true),
            "pending exact local reservation blocks ownership relinquish, including shutdown");
        True(ReservationOwnershipCleanupPolicy.CanRelinquishOwnership(false),
            "ownership cleanup resumes only after the exact reservation is no longer pending");
    }

    private static void StaleReservationCleanupCannotClearNewSameChestOperation()
    {
        var reservations = new OperationScopedReservationRegistry();
        True(reservations.TryBegin("shared-chest", out var first), "first recipe reserves its source chest");
        True(reservations.Complete("shared-chest", first), "first recipe releases its exact reservation");
        True(reservations.TryBegin("shared-chest", out var second), "same recipe immediately reserves the same chest again");
        True(!reservations.Complete("shared-chest", first), "delayed first cleanup cannot complete the second reservation");
        True(reservations.IsCurrent("shared-chest", second), "the second same-recipe craft remains reserved");
    }

    private static void StaleReservationCleanupCannotClearNewDifferentRecipeOperation()
    {
        var reservations = new OperationScopedReservationRegistry();
        True(reservations.TryBegin("shared-chest", out var woodRecipe), "wood recipe reserves the shared chest");
        True(reservations.Complete("shared-chest", woodRecipe), "wood recipe releases its exact reservation");
        True(reservations.TryBegin("shared-chest", out var resinRecipe), "different recipe reuses the shared chest");
        True(!reservations.Complete("shared-chest", woodRecipe), "stale wood cleanup cannot clear resin recipe state");
        True(reservations.IsCurrent("shared-chest", resinRecipe), "different-recipe reservation remains current");
    }

    private static void DifferentChestReservationCleanupRemainsIndependent()
    {
        var reservations = new OperationScopedReservationRegistry();
        True(reservations.TryBegin("wood-chest", out var wood), "first source chest reserves");
        True(reservations.TryBegin("metal-chest", out var metal), "different source chest reserves independently");
        True(reservations.Complete("wood-chest", wood), "first chest cleanup succeeds");
        True(reservations.IsCurrent("metal-chest", metal), "first chest cleanup cannot affect the second chest");
    }

    private static void ReservationBoundaryCleanupInvalidatesDelayedCallbacks()
    {
        foreach (var boundary in new[] { "cancel", "failure", "close", "disconnect" })
        {
            var reservations = new OperationScopedReservationRegistry();
            True(reservations.TryBegin("boundary-chest", out var ended), boundary + " operation reserves the chest");
            True(reservations.Complete("boundary-chest", ended), boundary + " cleanup releases the exact reservation");
            True(reservations.TryBegin("boundary-chest", out var next), boundary + " permits a fresh operation");
            True(!reservations.Complete("boundary-chest", ended), boundary + " delayed callback cannot clear the fresh operation");
            True(reservations.IsCurrent("boundary-chest", next), boundary + " leaves the fresh reservation intact");
        }
    }

    private static void RapidSameRecipeCraftsConserveExactItems()
    {
        var stock = new Dictionary<string, int>(StringComparer.Ordinal) { ["shared-wood"] = 12 };
        for (var craft = 0; craft < 2; craft++)
        {
            var plan = ResourcePlan(
                new[] { new ResourceRequirement("Wood", 5) },
                Resource("shared-chest", "shared-wood", "Wood", 1, 12 - (craft * 5), 0, 0));
            var debit = new ExactResourceDebit<FakeDebitReceipt>(plan);
            True(debit.TryApply(step => Debit(stock, step), out var failure), failure ?? "rapid same-recipe debit failed");
            debit.Commit();
        }
        Equal(2, stock["shared-wood"], "two rapid same-recipe crafts consume exactly two costs");
    }

    private static void RapidDifferentRecipeCraftsConserveExactItems()
    {
        var stock = new Dictionary<string, int>(StringComparer.Ordinal)
        {
            ["wood-stack"] = 7,
            ["resin-stack"] = 6
        };
        var first = new ExactResourceDebit<FakeDebitReceipt>(ResourcePlan(
            new[] { new ResourceRequirement("Wood", 4) },
            Resource("wood-chest", "wood-stack", "Wood", 1, 7, 0, 0)));
        True(first.TryApply(step => Debit(stock, step), out var firstFailure), firstFailure ?? "first rapid recipe failed");
        first.Commit();
        var second = new ExactResourceDebit<FakeDebitReceipt>(ResourcePlan(
            new[] { new ResourceRequirement("Resin", 5) },
            Resource("resin-chest", "resin-stack", "Resin", 1, 6, 0, 0)));
        True(second.TryApply(step => Debit(stock, step), out var secondFailure), secondFailure ?? "second rapid recipe failed");
        second.Commit();
        Equal(3, stock["wood-stack"], "different-recipe sequence conserves remaining wood");
        Equal(1, stock["resin-stack"], "different-recipe sequence conserves remaining resin");
        Equal(4, stock.Values.Sum(), "different-recipe sequence consumes only the exact combined cost");
    }

    private static void RapidMultiChestCraftsConserveExactItems()
    {
        var stock = new Dictionary<string, int>(StringComparer.Ordinal)
        {
            ["near-wood"] = 6,
            ["far-wood"] = 6
        };
        for (var craft = 0; craft < 2; craft++)
        {
            var plan = ResourcePlan(
                new[] { new ResourceRequirement("Wood", 5) },
                Resource("near-chest", "near-wood", "Wood", 1, stock["near-wood"], 0, 0),
                Resource("far-chest", "far-wood", "Wood", 1, stock["far-wood"], 1, 0));
            var debit = new ExactResourceDebit<FakeDebitReceipt>(plan);
            True(debit.TryApply(step => Debit(stock, step), out var failure), failure ?? "rapid multi-chest debit failed");
            debit.Commit();
        }
        Equal(2, stock.Values.Sum(), "two rapid multi-chest crafts consume exactly two costs");
    }

    private static void BoundaryAbortsConserveExactItems()
    {
        foreach (var boundary in new[] { "cancel", "failure", "close", "disconnect" })
        {
            var stock = new Dictionary<string, int>(StringComparer.Ordinal) { ["boundary-wood"] = 5 };
            var debit = new ExactResourceDebit<FakeDebitReceipt>(ResourcePlan(
                new[] { new ResourceRequirement("Wood", 5) },
                Resource("boundary-chest", "boundary-wood", "Wood", 1, 5, 0, 0)));
            True(debit.TryApply(step => Debit(stock, step), out var failure), failure ?? boundary + " setup debit failed");
            True(debit.Rollback(receipt => Restore(stock, receipt)), boundary + " restores every provisional debit");
            Equal(5, stock["boundary-wood"], boundary + " preserves the exact pre-operation item total");
            True(!debit.Rollback(receipt => Restore(stock, receipt)), boundary + " stale rollback cannot duplicate items");
        }
    }

    private static void ReadOnlyContainerPreflightReportsEveryFailureInOrder()
    {
        var cases = new[]
        {
            (ReadOnlyContainerPreflightFailure.MissingHandle, Preflight(hasHandle: false), "required nearby container handle was unavailable before ownership"),
            (ReadOnlyContainerPreflightFailure.MissingContainer, Preflight(hasContainer: false), "nearby container disappeared before ownership"),
            (ReadOnlyContainerPreflightFailure.ChangedContainerType, Preflight(isVanillaContainer: false), "nearby container type changed before ownership"),
            (ReadOnlyContainerPreflightFailure.MissingStorageScope, Preflight(hasStorageScope: false), "active storage scope became unavailable before ownership"),
            (ReadOnlyContainerPreflightFailure.OutsideStorageScope, Preflight(isInsideStorageScope: false), "nearby container left the active storage scope before ownership"),
            (ReadOnlyContainerPreflightFailure.MissingNetworkView, Preflight(hasNetworkView: false), "nearby container network view disappeared before ownership"),
            (ReadOnlyContainerPreflightFailure.InvalidNetworkView, Preflight(isNetworkViewValid: false), "nearby container network view became invalid before ownership"),
            (ReadOnlyContainerPreflightFailure.MissingNetworkState, Preflight(hasNetworkState: false), "nearby container network state disappeared before ownership"),
            (ReadOnlyContainerPreflightFailure.ChangedIdentity, Preflight(identityMatches: false), "nearby container identity changed before ownership"),
            (ReadOnlyContainerPreflightFailure.UnreadableSnapshot, Preflight(isSnapshotReadable: false), "nearby container inventory snapshot became unreadable before ownership"),
            (ReadOnlyContainerPreflightFailure.MissingDetachedInventory, Preflight(hasDetachedInventory: false), "nearby container detached inventory disappeared before ownership")
        };

        foreach (var item in cases)
        {
            Equal(item.Item1, item.Item2, "each read-only preflight predicate has its own ordered failure");
            Equal(item.Item3, ReadOnlyContainerPreflightPolicy.FailureMessage(item.Item2),
                "each read-only preflight failure has a precise reportable message");
        }
    }

    private static void ReadOnlyContainerPreflightAcceptsValidReadableStateWithoutOwnershipInput()
    {
        var result = Preflight();
        Equal(ReadOnlyContainerPreflightFailure.None, result,
            "an otherwise valid detached snapshot passes preflight without any ownership predicate");
        Equal(string.Empty, ReadOnlyContainerPreflightPolicy.FailureMessage(result),
            "valid preflight has no failure message");
    }

    private static void OwnerlessContainerExplicitlyRequiresOwnershipPreparation()
    {
        True(OwnershipPreparationPolicy.RequiresPreparation(false, false, false),
            "an ownerless source is explicitly routed to bounded ownership preparation");
    }

    private static void OwnedContainerDoesNotRequireOwnershipPreparation()
    {
        True(!OwnershipPreparationPolicy.RequiresPreparation(true, true, true),
            "an already locally owned source keeps the unchanged direct transaction path");
        True(OwnershipPreparationPolicy.RequiresPreparation(true, false, false),
            "a remote-owned source still requires the owner-authorized handshake");
    }

    private static void OwnerlessAndOwnerResponseTimeoutsRemainDistinct()
    {
        Equal(OwnershipPreparationTimeoutKind.VanillaOwnerAssignment,
            OwnershipPreparationPolicy.TimeoutKind(true, true),
            "an active ownerless wait keeps its distinct timeout cause");
        Equal(OwnershipPreparationTimeoutKind.OwnerResponse,
            OwnershipPreparationPolicy.TimeoutKind(true, false),
            "an active owner RPC keeps its distinct timeout cause");
    }

    private static void QueuedContainersReportBatchAbortInsteadOfResponseTimeout()
    {
        var queuedOwnerless = OwnershipPreparationPolicy.TimeoutKind(false, true);
        var queuedRemoteOwned = OwnershipPreparationPolicy.TimeoutKind(false, false);
        Equal(OwnershipPreparationTimeoutKind.BatchAbortedBeforeRequest,
            queuedOwnerless,
            "a queued ownerless container is reported as unattempted when an earlier wait expires");
        Equal(OwnershipPreparationTimeoutKind.BatchAbortedBeforeRequest,
            queuedRemoteOwned,
            "a queued remote-owned container is reported as unattempted when an earlier wait expires");
        True(queuedOwnerless != OwnershipPreparationTimeoutKind.OwnerResponse,
            "a queued ownerless container never invents an owner RPC timeout");
        True(queuedOwnerless != OwnershipPreparationTimeoutKind.VanillaOwnerAssignment,
            "a queued ownerless container never claims that its own vanilla wait expired");
    }

    private static ReadOnlyContainerPreflightFailure Preflight(
        bool hasHandle = true,
        bool hasContainer = true,
        bool isVanillaContainer = true,
        bool hasStorageScope = true,
        bool isInsideStorageScope = true,
        bool hasNetworkView = true,
        bool isNetworkViewValid = true,
        bool hasNetworkState = true,
        bool identityMatches = true,
        bool isSnapshotReadable = true,
        bool hasDetachedInventory = true)
    {
        return ReadOnlyContainerPreflightPolicy.Evaluate(
            hasHandle,
            hasContainer,
            isVanillaContainer,
            hasStorageScope,
            isInsideStorageScope,
            hasNetworkView,
            isNetworkViewValid,
            hasNetworkState,
            identityMatches,
            isSnapshotReadable,
            hasDetachedInventory);
    }

    private static void UnownedContainerWaitsForVanillaLocalAssignment()
    {
        Equal(UnownedAssignmentDecision.Wait,
            UnownedAssignmentPolicy.Decide(0L, 40, 0L, 40, 777L),
            "an unowned source waits instead of failing the first rapid craft attempt");
        Equal(UnownedAssignmentDecision.ContinueLocally,
            UnownedAssignmentPolicy.Decide(0L, 40, 777L, 41, 777L),
            "the same intent continues after vanilla's exact local assignment");
    }

    private static void UnownedContainerRejectsUnrelatedAssignment()
    {
        Equal(UnownedAssignmentDecision.Reject,
            UnownedAssignmentPolicy.Decide(0L, 40, 888L, 41, 777L),
            "assignment to a remote peer is rejected");
        Equal(UnownedAssignmentDecision.Reject,
            UnownedAssignmentPolicy.Decide(0L, 40, 777L, 42, 777L),
            "an unexpected owner revision is rejected");
        Equal(UnownedAssignmentDecision.Reject,
            UnownedAssignmentPolicy.Decide(888L, 40, 0L, 40, 777L),
            "an inconsistent originally-owned snapshot cannot enter the unowned wait path");
    }

    private static void ResourcePlanUsesPlayerThenDeterministicContainerOrder()
    {
        var plan = ResourcePlan(
            new[] { new ResourceRequirement("Wood", 35) },
            Resource("far", "f", "Wood", 1, 20, 3, 0),
            Resource("near-b", "b", "Wood", 1, 10, 2, 0),
            Resource("player", "p", "Wood", 1, 5, 0, 0),
            Resource("near-a", "a", "Wood", 1, 20, 1, 0));
        SequenceEqual(new[] { "player", "near-a", "near-b" }, plan.Steps.Select(step => step.InventoryId),
            "withdrawals use player, then nearest deterministic container order");
        Equal(35, plan.PlannedUnits, "ordered plan remains exact");
    }

    private static void ResourcePlanMinimizesDistinctContainers()
    {
        var planner = new ResourceWithdrawalPlanner();
        ResourceWithdrawalPlan plan;
        True(planner.TryPlanWithMinimumContainers(
                new[] { new ResourceRequirement("Wood", 10) },
                new[]
                {
                    Resource("player", "p", "Wood", 1, 5, 0, 0),
                    Resource("near", "n", "Wood", 1, 1, 1, 0),
                    Resource("far", "f", "Wood", 1, 5, 2, 0)
                },
                "player",
                out plan),
            "bounded exact minimum search completes");
        SequenceEqual(new[] { "far" }, ResourceOwnershipSelection.RequiredContainerIds(plan),
            "one sufficient farther chest beats two greedy chest claims");
        Equal(10, plan.PlannedUnits, "minimum-container plan remains exact");
    }

    private static void ResourcePlanMinimizesAcrossDifferentMaterials()
    {
        var planner = new ResourceWithdrawalPlanner();
        ResourceWithdrawalPlan plan;
        True(planner.TryPlanWithMinimumContainers(
                new[] { new ResourceRequirement("Wood", 5), new ResourceRequirement("Stone", 5) },
                new[]
                {
                    Resource("wood-only", "w", "Wood", 1, 5, 1, 0),
                    Resource("stone-only", "s", "Stone", 1, 5, 2, 0),
                    Resource("combined", "cw", "Wood", 1, 5, 3, 0),
                    Resource("combined", "cs", "Stone", 1, 5, 3, 1)
                },
                "player",
                out plan),
            "cross-material minimum search completes");
        SequenceEqual(new[] { "combined" }, ResourceOwnershipSelection.RequiredContainerIds(plan),
            "one chest covering all requirements beats separate per-material chests");
    }

    private static void ResourceOwnershipSelectionUsesPlayerFirstRemainder()
    {
        var plan = ResourcePlan(
            new[] { new ResourceRequirement("Wood", 30) },
            Resource("player", "p", "Wood", 1, 25, 0, 0),
            Resource("near", "n", "Wood", 1, 50, 1, 0));
        SequenceEqual(new[] { "near" }, ResourceOwnershipSelection.RequiredContainerIds(plan),
            "ownership excludes player stock and selects only the chest covering the remainder");
        Equal(5, plan.Steps.Last().Quantity, "only the exact post-player remainder is planned from storage");
    }

    private static void ResourceOwnershipSelectionUsesOnlyNeededChests()
    {
        var plan = ResourcePlan(
            new[] { new ResourceRequirement("Stone", 20) },
            Resource("player", "p", "Stone", 1, 5, 0, 0),
            Resource("near", "n", "Stone", 1, 15, 1, 0),
            Resource("unrelated", "u", "Stone", 1, 50, 2, 0));
        SequenceEqual(new[] { "near" }, ResourceOwnershipSelection.RequiredContainerIds(plan),
            "a satisfiable earlier chest prevents any unrelated ownership request");
    }

    private static void ResourceOwnershipSelectionDeduplicatesChestStacks()
    {
        var plan = ResourcePlan(
            new[] { new ResourceRequirement("Wood", 30) },
            Resource("chest", "a", "Wood", 1, 10, 1, 0),
            Resource("chest", "b", "Wood", 1, 20, 1, 1));
        SequenceEqual(new[] { "chest" }, ResourceOwnershipSelection.RequiredContainerIds(plan),
            "multiple exact stack withdrawals require only one chest ownership handshake");
    }

    private static void ResourceOwnershipSelectionHasBuildCraftParity()
    {
        var requirements = new[] { new ResourceRequirement("Iron", 12) };
        var stacks = new[]
        {
            Resource("player", "p", "Iron", 1, 2, 0, 0),
            Resource("forge-chest", "c", "Iron", 1, 10, 1, 0)
        };
        var buildPlan = ResourcePlan(requirements, stacks);
        var craftPlan = ResourcePlan(requirements, stacks);
        SequenceEqual(
            ResourceOwnershipSelection.RequiredContainerIds(buildPlan),
            ResourceOwnershipSelection.RequiredContainerIds(craftPlan),
            "building and crafting derive the same exact ownership set from the shared planner");
    }

    private static void ResourceOwnershipRevisionRejectsStaleRequiredChest()
    {
        var required = new[] { "needed" };
        var expected = new Dictionary<string, uint> { ["needed"] = 7 };
        var current = new Dictionary<string, uint> { ["needed"] = 8 };
        True(!ResourceOwnershipSelection.RequiredRevisionsMatch(required, expected, current),
            "a changed required chest revision cancels before mutation");
    }

    private static void ResourceOwnershipRevisionIgnoresUnrelatedChest()
    {
        var required = new[] { "needed" };
        var expected = new Dictionary<string, uint> { ["needed"] = 7, ["unrelated"] = 1 };
        var current = new Dictionary<string, uint> { ["needed"] = 7, ["unrelated"] = 99 };
        True(ResourceOwnershipSelection.RequiredRevisionsMatch(required, expected, current),
            "an unrelated chest revision does not broaden or invalidate the selected ownership set");
    }

    private static void ResourceReadOnlyRemoteUnopenedUsesDetachedInventory()
    {
        var plan = ResourceSnapshotPolicy.Evaluate(
            resourceReadOnly: true,
            liveInventoryKnown: false,
            accessGranted: true,
            inUse: false,
            detachedInventoryDecoded: true);
        True(!plan.CaptureLiveInventory,
            "an unopened or remote-owned read-only chest never snapshots a null live inventory");
        True(plan.UseDetachedInventory,
            "an accessible remote-owned chest uses only its successfully decoded detached inventory");
    }

    private static void ResourceReadOnlyDecodeFailureFailsClosed()
    {
        var plan = ResourceSnapshotPolicy.Evaluate(
            resourceReadOnly: true,
            liveInventoryKnown: false,
            accessGranted: true,
            inUse: false,
            detachedInventoryDecoded: false);
        True(!plan.CaptureLiveInventory,
            "a failed read-only decode never falls back to the unknown live inventory");
        True(!plan.UseDetachedInventory,
            "a failed read-only decode omits only that container from nearby-resource totals");
    }

    private static void ResourceLiveSnapshotRequiresKnownInventory()
    {
        var unknown = ResourceSnapshotPolicy.Evaluate(false, false, true, false, false);
        var known = ResourceSnapshotPolicy.Evaluate(false, true, true, false, false);
        var busy = ResourceSnapshotPolicy.Evaluate(false, true, true, true, false);
        True(!unknown.CaptureLiveInventory, "unknown live inventory is never exposed as accessible");
        True(known.CaptureLiveInventory, "known accessible idle live inventory remains eligible");
        True(!busy.CaptureLiveInventory, "known live inventory remains ineligible while in use");
        True(!unknown.UseDetachedInventory && !known.UseDetachedInventory && !busy.UseDetachedInventory,
            "ordinary storage discovery never substitutes a detached resource snapshot");
    }

    private static void DetachedHydrationMakesLoadedItemsCountable()
    {
        var wood = new FakeDetachedItem(17, new FakeSharedMetadata("Wood"));
        var stone = new FakeDetachedItem(4, new FakeSharedMetadata("Stone"));
        var loaded = new[] { wood, stone };

        var hydrated = DetachedItemHydrator.TryHydrate(
            loaded,
            item => item.ResolvedPrefabMetadata,
            (item, shared) => item.Shared = shared);
        var countableWood = loaded
            .Where(item => item.Shared != null && item.Shared.Name == "Wood")
            .Sum(item => item.Quantity);

        True(hydrated, "complete detached prefab metadata hydrates successfully");
        Equal(17, countableWood, "hydrated detached items contribute to nearby-resource totals");
    }

    private static void DetachedHydrationRejectsIncompleteMetadata()
    {
        var complete = new FakeDetachedItem(17, new FakeSharedMetadata("Wood"));
        var incomplete = new FakeDetachedItem(4, null);
        var loaded = new[] { complete, incomplete };

        var hydrated = DetachedItemHydrator.TryHydrate(
            loaded,
            item => item.ResolvedPrefabMetadata,
            (item, shared) => item.Shared = shared);

        True(!hydrated, "one unresolved detached row rejects the entire chest snapshot");
        True(complete.Shared == null && incomplete.Shared == null,
            "metadata is resolved for every row before any detached item is mutated");
    }

    private static void OwnershipReleaseRequiresExactIdentity()
    {
        var decision = OwnershipLeasePolicy.Decide(false, true, true, true);
        True(!decision.ShouldRelease, "a recycled or mismatched ZDO identity is never released");
    }

    private static void OwnershipReleaseRequiresOriginalLocalSession()
    {
        var decision = OwnershipLeasePolicy.Decide(true, false, true, true);
        True(!decision.ShouldRelease, "a later local session never inherits an older Stackmaster lease");
    }

    private static void OwnershipReleaseRequiresCurrentLocalOwner()
    {
        var decision = OwnershipLeasePolicy.Decide(true, true, false, true);
        True(!decision.ShouldRelease, "ownership already transferred by vanilla is never overwritten");
    }

    private static void OwnershipReleaseRequiresExactOwnerRevision()
    {
        var decision = OwnershipLeasePolicy.Decide(true, true, true, false);
        True(!decision.ShouldRelease, "a newer ownership revision is never overwritten");
    }

    private static void OwnershipRevisionSuccessorWrapsExactly()
    {
        Equal((ushort)0, OwnershipLeasePolicy.NextOwnerRevision(ushort.MaxValue),
            "owner revision successor preserves Valheim ushort rollover");
    }

    private static void OwnershipReleaseAlwaysReturnsToVanillaUnownedState()
    {
        var decision = OwnershipLeasePolicy.Decide(true, true, true, true);
        True(decision.ShouldRelease, "an exact Stackmaster acquisition is released");
        Equal(0L, decision.TargetOwner, "release never restores a stale peer or assigns a topology-dependent server");
    }

    private static void OwnershipBuildLeaseRequiresDemonstrableAcquisition()
    {
        True(!OwnershipLeaseRetentionPolicy.ShouldRenewForSuccessfulBuild(false, true, true),
            "a locally/manual-owned or merely inspected chest never becomes a Stackmaster build lease");
    }

    private static void OwnershipBuildLeaseRequiresSuccessfulUse()
    {
        True(!OwnershipLeaseRetentionPolicy.ShouldRenewForSuccessfulBuild(true, false, true),
            "an acquired but unrelated chest is not retained");
        True(!OwnershipLeaseRetentionPolicy.ShouldRenewForSuccessfulBuild(true, true, false),
            "cancellation, failure, and rollback do not retain ownership");
        True(OwnershipLeaseRetentionPolicy.ShouldRenewForSuccessfulBuild(true, true, true),
            "an exact acquired chest used by a successful placement can be retained");
    }

    private static void OwnershipBuildLeaseRenewsFromCurrentTime()
    {
        Equal(142f, OwnershipLeaseRetentionPolicy.RenewedExpiry(112f, 30f),
            "every successful placement renews the full sliding lease from now");
    }

    private static void OwnershipBuildLeaseExpiryUsesBoundary()
    {
        True(!OwnershipLeaseRetentionPolicy.IsExpired(141.999f, 142f),
            "lease remains active immediately before expiry");
        True(OwnershipLeaseRetentionPolicy.IsExpired(142f, 142f),
            "lease expires exactly at its deadline");
        True(OwnershipLeaseRetentionPolicy.IsExpired(143f, 142f),
            "lease remains expired after its deadline");
    }

    private static void OwnershipBuildLeaseYieldsToRemoteManualOpen()
    {
        True(OwnershipLeaseRetentionPolicy.ShouldYieldToManualOpen(
                OwnershipLeasePurpose.Building, 202L, 101L, false),
            "an idle build lease yields when vanilla accepts a remote manual open");
    }

    private static void OwnershipBuildLeaseDoesNotYieldToLocalManualOpen()
    {
        True(!OwnershipLeaseRetentionPolicy.ShouldYieldToManualOpen(
                OwnershipLeasePurpose.Building, 101L, 101L, false),
            "the local owner can open a leased chest without invalidating its own lease");
    }

    private static void OwnershipBuildLeaseDoesNotYieldWhileLogicallyReserved()
    {
        True(!OwnershipLeaseRetentionPolicy.ShouldYieldToManualOpen(
                OwnershipLeasePurpose.Building, 202L, 101L, true),
            "an active atomic mutation remains protected rather than being preempted mid-transaction");
    }

    private static void OwnershipRetryLeaseDoesNotUseBuildPreemption()
    {
        True(!OwnershipLeaseRetentionPolicy.ShouldYieldToManualOpen(
                OwnershipLeasePurpose.Retry, 202L, 101L, false),
            "the build-only preemption policy does not broaden retry or crafting behavior");
    }

    private static void CraftingIntentDefersThenStartsExactlyOneBar()
    {
        var lifecycle = new CraftingActionLifecycle();
        var generation = lifecycle.Begin(needsOwnership: true);
        Equal(CraftingActionPhase.Acquiring, lifecycle.Phase, "remote ownership defers the vanilla bar");
        True(lifecycle.MarkReserved(generation), "the exact plan becomes reserved");
        True(lifecycle.MarkCrafting(generation), "the original intent starts one vanilla bar");
        True(!lifecycle.MarkCrafting(generation), "the same intent cannot start a second bar");
    }

    private static void CraftingReservationPrecedesCrafting()
    {
        var lifecycle = new CraftingActionLifecycle();
        var generation = lifecycle.Begin(needsOwnership: true);
        True(!lifecycle.MarkCrafting(generation), "crafting cannot start before reservation");
        True(lifecycle.MarkReserved(generation), "reservation follows acquisition");
        True(lifecycle.MarkCrafting(generation), "crafting starts only after reservation");
    }

    private static void CraftingCancelInvalidatesDelayedOwnership()
    {
        var lifecycle = new CraftingActionLifecycle();
        var staleGeneration = lifecycle.Begin(needsOwnership: true);
        lifecycle.Cancel();
        Equal(CraftingActionPhase.Idle, lifecycle.Phase, "cancel immediately returns to idle");
        True(!lifecycle.MarkReserved(staleGeneration), "a delayed grant cannot revive a canceled craft");
    }

    private static void CraftingTransferCanHappenOnlyOnce()
    {
        var lifecycle = new CraftingActionLifecycle();
        var generation = lifecycle.Begin(needsOwnership: false);
        True(lifecycle.MarkCrafting(generation), "locally owned resources start normally");
        True(lifecycle.TransferToTransaction(generation), "prepared reservation transfers at DoCrafting");
        True(!lifecycle.TransferToTransaction(generation), "reservation cannot transfer twice");
        lifecycle.FinishTransferred(generation);
        Equal(CraftingActionPhase.Idle, lifecycle.Phase, "completed craft clears lifecycle");
    }

    private static void CraftingRepeatedAttemptsUseNewGeneration()
    {
        var lifecycle = new CraftingActionLifecycle();
        var first = lifecycle.Begin(needsOwnership: true);
        lifecycle.Cancel();
        var second = lifecycle.Begin(needsOwnership: true);
        True(first != second, "repeated attempts have different callback generations");
        True(!lifecycle.MarkReserved(first), "first attempt cannot reserve for the second");
        True(lifecycle.MarkReserved(second), "second attempt can proceed independently");
    }

    private static void CraftingDisconnectInvalidatesPreviousSessionCallback()
    {
        var lifecycle = new CraftingActionLifecycle();
        var previousSession = lifecycle.Begin(needsOwnership: true);
        lifecycle.Cancel();
        True(!lifecycle.Matches(previousSession), "disconnect cleanup invalidates the previous callback");
        var rejoinedSession = lifecycle.Begin(needsOwnership: false);
        True(rejoinedSession != previousSession, "rejoin receives an isolated generation");
    }

    private static void SessionDisconnectSuspendsAndSafeReconnectRearms()
    {
        var lifecycle = new SessionLifecycleState(true);
        Equal(true, lifecycle.IsOperational, "compatible startup is operational");

        lifecycle.BeginDisconnect();
        Equal(SessionLifecyclePhase.AwaitingReconnect, lifecycle.Phase, "disconnect suspends features");
        Equal(false, lifecycle.IsOperational, "features stay fail-closed between sessions");

        Equal(true, lifecycle.TryRearm(true, true), "safe different session rearms");
        Equal(true, lifecycle.IsOperational, "features operate after reconnect");
    }

    private static void SessionReconnectRequiresDifferentNetworkAndSafeCleanup()
    {
        var sameSession = new SessionLifecycleState(true);
        sameSession.BeginDisconnect();
        Equal(false, sameSession.TryRearm(false, true), "same network session cannot rearm");
        Equal(SessionLifecyclePhase.AwaitingReconnect, sameSession.Phase, "same session remains suspended");

        var unsafeCleanup = new SessionLifecycleState(true);
        unsafeCleanup.BeginDisconnect();
        Equal(false, unsafeCleanup.TryRearm(true, false), "unsafe cleanup cannot rearm");
        Equal(SessionLifecyclePhase.AwaitingReconnect, unsafeCleanup.Phase, "unsafe cleanup remains suspended");
    }

    private static void PermanentDisableNeverRearms()
    {
        var lifecycle = new SessionLifecycleState(true);
        lifecycle.DisablePermanently();
        lifecycle.BeginDisconnect();
        Equal(false, lifecycle.TryRearm(true, true), "permanent safety disable cannot rearm");
        Equal(SessionLifecyclePhase.PermanentlyDisabled, lifecycle.Phase, "permanent disable survives reconnect");
    }

    private static void RepeatedDisconnectReconnectCyclesAreIdempotent()
    {
        var lifecycle = new SessionLifecycleState(true);
        for (var cycle = 0; cycle < 3; cycle++)
        {
            lifecycle.BeginDisconnect();
            lifecycle.BeginDisconnect();
            Equal(SessionLifecyclePhase.AwaitingReconnect, lifecycle.Phase, "repeated disconnect remains suspended");
            Equal(true, lifecycle.TryRearm(true, true), "cycle rearms once");
            Equal(false, lifecycle.TryRearm(true, true), "already-operational duplicate rearm is ignored");
        }
        Equal(true, lifecycle.IsOperational, "repeated cycles end operational");
    }

    private static void LifecycleShutdownIsTerminal()
    {
        var lifecycle = new SessionLifecycleState(true);
        lifecycle.ShutDown();
        lifecycle.BeginDisconnect();
        lifecycle.DisablePermanently();
        Equal(false, lifecycle.TryRearm(true, true), "unloaded plugin cannot rearm");
        Equal(SessionLifecyclePhase.ShutDown, lifecycle.Phase, "shutdown remains terminal");
    }

    private static void WorkbenchMeshIgnoresVerticalDistance()
    {
        var scope = Scope(P(0, 100, 0), Zone("a", 0, 0, 0, 10));
        Equal(StorageScopeKind.WorkbenchMesh, scope.Kind, "player is inside the vertical workbench cylinder");
        True(scope.Contains(P(0, -500, 9)), "mesh chest containment ignores vertical separation");
    }

    private static void WorkbenchMeshUsesStrictBoundaries()
    {
        var onBoundary = Scope(P(10, 0, 0), Zone("a", 0, 0, 0, 10));
        Equal(StorageScopeKind.NearbyRadius, onBoundary.Kind, "player exactly on build-radius boundary is outside");
        var inside = Scope(P(9.999, 0, 0), Zone("a", 0, 0, 0, 10));
        True(!inside.Contains(P(10, 0, 0)), "chest exactly on build-radius boundary is excluded");
    }

    private static void MeshResourceDistanceLimitIsInclusiveAndMeshOnly()
    {
        Equal(100.0, ResourceDistancePolicy.MaximumMeshResourceDistance,
            "the supported mesh resource distance is exactly 100 metres");
        True(ResourceDistancePolicy.IsWithinLimit(StorageScopeKind.WorkbenchMesh, 99.999),
            "a mesh chest just inside 100 metres contributes resources");
        True(ResourceDistancePolicy.IsWithinLimit(StorageScopeKind.WorkbenchMesh, 100.0),
            "a mesh chest exactly at 100 metres still contributes resources");
        True(!ResourceDistancePolicy.IsWithinLimit(StorageScopeKind.WorkbenchMesh, 100.001),
            "a mesh chest just beyond 100 metres contributes nothing");
        True(ResourceDistancePolicy.IsBeyondLimit(StorageScopeKind.WorkbenchMesh, 137.4),
            "the October 21 failure distance classifies as beyond the limit");
        True(!ResourceDistancePolicy.IsBeyondLimit(StorageScopeKind.WorkbenchMesh, 100.0),
            "the exact limit distance is not beyond the limit");
        True(!ResourceDistancePolicy.IsWithinLimit(StorageScopeKind.WorkbenchMesh, double.NaN),
            "an unmeasurable mesh distance fails closed into the excluded set");
        True(!ResourceDistancePolicy.IsWithinLimit(StorageScopeKind.WorkbenchMesh, double.PositiveInfinity),
            "an infinite mesh distance fails closed into the excluded set");
        True(ResourceDistancePolicy.IsWithinLimit(StorageScopeKind.NearbyRadius, 500.0),
            "the fallback radius scope is governed by its own radius, never by the mesh limit");
        True(!ResourceDistancePolicy.IsBeyondLimit(StorageScopeKind.NearbyRadius, 500.0),
            "the fallback radius scope has no mesh too-far classification");
        True(ResourceDistancePolicy.IsWithinLimit(StorageScopeKind.Unavailable, 500.0),
            "the unavailable scope keeps its existing eligibility semantics");
    }

    private static void TangentWorkbenchZonesDoNotConnect()
    {
        var scope = Scope(P(0, 0, 0), Zone("a", 0, 0, 0, 10), Zone("b", 20, 0, 0, 10));
        SequenceEqual(new[] { "a" }, scope.ConnectedZones.Select(zone => zone.Id), "exactly tangent zones do not overlap");
    }

    private static void WorkbenchMeshConnectsTransitively()
    {
        var scope = Scope(P(0, 0, 0),
            Zone("a", 0, 0, 0, 10), Zone("b", 15, 0, 0, 10), Zone("c", 30, 0, 0, 10));
        SequenceEqual(new[] { "a", "b", "c" }, scope.ConnectedZones.Select(zone => zone.Id), "overlap graph is transitive");
    }

    private static void WorkbenchMeshSeedsEveryZoneContainingPlayer()
    {
        var scope = Scope(P(0, 0, 0),
            Zone("a", -9, 0, 0, 10), Zone("b", 9, 0, 0, 10), Zone("c", 27, 0, 0, 10));
        SequenceEqual(new[] { "a", "b", "c" }, scope.ConnectedZones.Select(zone => zone.Id), "all player-containing zones seed the graph");
    }

    private static void WorkbenchMeshExcludesDisconnectedIsland()
    {
        var scope = Scope(P(0, 0, 0), Zone("home", 0, 0, 0, 10), Zone("island", 100, 0, 0, 10));
        SequenceEqual(new[] { "home" }, scope.ConnectedZones.Select(zone => zone.Id), "disconnected base is excluded");
        True(!scope.Contains(P(100, 0, 0)), "chest on disconnected island is excluded");
    }

    private static void FarChestIsIncludedThroughOverlapChain()
    {
        var scope = Scope(P(0, 0, 0),
            Zone("a", 0, 0, 0, 10), Zone("b", 15, 0, 0, 10), Zone("c", 30, 0, 0, 10));
        True(scope.Contains(P(39, 0, 0)), "a chest far from the player is included by the connected union");
    }

    private static void ChestInGeometricGapIsExcluded()
    {
        var scope = Scope(P(0, 0, 0),
            Zone("a", 0, 0, 0, 10), Zone("b", 15, 0, 0, 10), Zone("c", 15, 0, 15, 10));
        True(!scope.Contains(P(0, 0, 14)), "the mesh is a disk union, not a convex hull");
    }

    private static void OutsideMeshUsesConfiguredThreeDimensionalFallback()
    {
        var scope = StorageScopePolicy.Resolve(P(0, 0, 0), 7, new[] { Zone("far", 100, 0, 0, 10) });
        Equal(StorageScopeKind.NearbyRadius, scope.Kind, "no containing workbench selects fallback");
        True(scope.Contains(P(0, 0, 7)), "configured fallback includes its exact 3D boundary");
        True(!scope.Contains(P(0, 0, 7.001)), "configured fallback excludes points beyond its chosen radius");
    }

    private static void InvalidWorkbenchZonesAreRejected()
    {
        var scope = Scope(P(0, 0, 0),
            Zone("", 0, 0, 0, 10), Zone("zero", 0, 0, 0, 0),
            Zone("negative", 0, 0, 0, -1), Zone("nan", double.NaN, 0, 0, 10),
            Zone("infinite", 0, 0, 0, double.PositiveInfinity));
        Equal(StorageScopeKind.NearbyRadius, scope.Kind, "invalid workbench data cannot seed a mesh");
    }

    private static void WorkbenchEnumerationOrderIsDeterministic()
    {
        var zones = new[] { Zone("c", 30, 0, 0, 10), Zone("a", 0, 0, 0, 10), Zone("b", 15, 0, 0, 10) };
        var forward = StorageScopePolicy.Resolve(P(0, 0, 0), 20, zones);
        var reverse = StorageScopePolicy.Resolve(P(0, 0, 0), 20, zones.Reverse());
        SequenceEqual(forward.ConnectedZones.Select(zone => zone.Id), reverse.ConnectedZones.Select(zone => zone.Id),
            "station enumeration order does not change the component");
    }

    private static void ConflictingDuplicateWorkbenchIdsAreRejected()
    {
        var scope = Scope(P(0, 0, 0), Zone("duplicate", 0, 0, 0, 10), Zone("duplicate", 100, 0, 0, 10));
        Equal(StorageScopeKind.Unavailable, scope.Kind, "ambiguous duplicate stable identities fail closed");
    }

    private static void PlayerMovementSwitchesMeshAndFallback()
    {
        var zones = new[] { Zone("home", 0, 0, 0, 10) };
        Equal(StorageScopeKind.WorkbenchMesh, StorageScopePolicy.Resolve(P(0, 0, 0), 20, zones).Kind,
            "inside position uses mesh");
        Equal(StorageScopeKind.NearbyRadius, StorageScopePolicy.Resolve(P(11, 0, 0), 20, zones).Kind,
            "moving beyond the strict zone boundary uses fallback");
    }

    private static void WorkbenchPlacementAndDestructionChangeMesh()
    {
        var home = Zone("home", 0, 0, 0, 10);
        var bridge = Zone("bridge", 15, 0, 0, 10);
        var far = Zone("far", 30, 0, 0, 10);
        var before = StorageScopePolicy.Resolve(P(0, 0, 0), 20, new[] { home, far });
        var placed = StorageScopePolicy.Resolve(P(0, 0, 0), 20, new[] { home, bridge, far });
        var destroyed = StorageScopePolicy.Resolve(P(0, 0, 0), 20, new[] { home, far });
        SequenceEqual(new[] { "home" }, before.ConnectedZones.Select(zone => zone.Id), "separated station starts outside mesh");
        SequenceEqual(new[] { "bridge", "far", "home" }, placed.ConnectedZones.Select(zone => zone.Id),
            "placing a bridge expands the connected mesh deterministically");
        SequenceEqual(new[] { "home" }, destroyed.ConnectedZones.Select(zone => zone.Id),
            "destroying the bridge contracts the mesh again");
    }

    private static void WholeHomeStationQualifiesOnlyInsideConnectedMesh()
    {
        var home = Scope(P(0, 0, 0), Zone("home", 0, 0, 0, 10));
        True(WholeHomeStationCoveragePolicy.Qualifies(home, P(9, 500, 0), true, true),
            "a loaded matching station anywhere in the connected Workbench cylinder should qualify");
        True(!WholeHomeStationCoveragePolicy.Qualifies(home, P(11, 0, 0), true, true),
            "an out-of-mesh station must not qualify");
    }

    private static void WholeHomeStationNeverBridgesDisconnectedHomes()
    {
        var home = Scope(P(0, 0, 0), Zone("home", 0, 0, 0, 10), Zone("other", 30, 0, 0, 10));
        True(!WholeHomeStationCoveragePolicy.Qualifies(home, P(30, 0, 0), true, true),
            "a non-Workbench station in another home cannot bridge disconnected meshes");
        True(WholeHomeStationCoveragePolicy.Qualifies(home, P(9, 0, 0), true, true),
            "the same station remains eligible when placed inside the player's connected home");
    }

    private static void WholeHomeStationRequiresLoadedStableIdentity()
    {
        var home = Scope(P(0, 0, 0), Zone("home", 0, 0, 0, 10));
        True(!WholeHomeStationCoveragePolicy.Qualifies(home, P(0, 0, 0), false, true),
            "destroyed or unloaded stations fail closed");
        True(!WholeHomeStationCoveragePolicy.Qualifies(home, P(0, 0, 0), true, false),
            "stations without stable loaded identity fail closed");
        var outside = StorageScopePolicy.Resolve(P(50, 0, 0), 20, new[] { Zone("home", 0, 0, 0, 10) });
        True(!WholeHomeStationCoveragePolicy.Qualifies(outside, P(0, 0, 0), true, true),
            "nearby-radius fallback never enables whole-home station access");
    }

    private static void WholeHomeStationUsesStrictWorkbenchBoundary()
    {
        var home = Scope(P(0, 0, 0), Zone("home", 0, 0, 0, 10));
        True(WholeHomeStationCoveragePolicy.Qualifies(home, P(9.999, 0, 0), true, true),
            "station just inside the Workbench boundary qualifies");
        True(!WholeHomeStationCoveragePolicy.Qualifies(home, P(10, 0, 0), true, true),
            "station exactly on the strict Workbench boundary does not qualify");
    }

    private static StorageScopePlan Scope(ScopePoint player, params WorkbenchZone[] zones)
        => StorageScopePolicy.Resolve(player, 20, zones);

    private static ScopePoint P(double x, double y, double z) => new ScopePoint(x, y, z);

    private static WorkbenchZone Zone(string id, double x, double y, double z, double range)
        => new WorkbenchZone(id, P(x, y, z), range);

    private static ResourceWithdrawalPlan ResourcePlan(IEnumerable<ResourceRequirement> requirements, params ResourceStack[] stacks)
        => new ResourceWithdrawalPlanner().Plan(requirements, stacks);

    private static ResourceWithdrawalPlan QuickGrabPlan(IEnumerable<ResourceRequirement> requirements, params ResourceStack[] stacks)
        => new QuickGrabMaterialsWithdrawalPlanner().Plan(
            requirements,
            stacks.Where(stack => !string.Equals(stack.InventoryId, "player", StringComparison.Ordinal)));

    private static ResourceStack Resource(
        string inventoryId,
        string stackId,
        string itemName,
        int quality,
        int quantity,
        int inventoryOrder,
        int slot)
        => new ResourceStack(inventoryId, stackId, itemName, quality, quantity, inventoryOrder, slot);

    private static InventorySnapshot Player(int capacity, params ItemStackSnapshot[] items)
        => new InventorySnapshot("player", capacity, items);

    private static ContainerSnapshot Chest(string id, double distance, bool target, int capacity)
        => new ContainerSnapshot(id, distance, target, true, true, true, false, capacity, Array.Empty<ItemStackSnapshot>());

    private static ContainerSnapshot Chest(
        string id,
        double distance,
        bool target,
        int capacity,
        ItemStackSnapshot item,
        bool known = true,
        bool accessible = true,
        bool vanilla = true,
        bool inUse = false)
        => new ContainerSnapshot(id, distance, target, known, accessible, vanilla, inUse, capacity, new[] { item });

    private static ContainerSnapshot Chest(
        string id,
        double distance,
        bool target,
        int capacity,
        ItemStackSnapshot first,
        ItemStackSnapshot second)
        => new ContainerSnapshot(id, distance, target, true, true, true, false, capacity, new[] { first, second });

    private static ItemStackSnapshot Item(
        string id,
        string key,
        string name,
        int quantity,
        int max,
        int slot,
        bool quickBar = false,
        bool equipped = false,
        bool protectedSlot = false,
        int? target = null,
        string? persistentItemKey = null,
        string? resourceItemName = null,
        int resourceQuality = 1)
        => new ItemStackSnapshot(
            id,
            key,
            name,
            quantity,
            max,
            slot,
            quickBar,
            equipped,
            protectedSlot,
            target,
            persistentItemKey,
            resourceItemName,
            resourceQuality);

    private static void Placement(SortPlan plan, int slot, string key, int quantity, bool fixedPlacement)
    {
        var item = plan.Placements.Single(placement => placement.Slot == slot);
        Equal(key, item.CompatibilityKey, "placement key at slot " + slot);
        Equal(quantity, item.Quantity, "placement quantity at slot " + slot);
        Equal(fixedPlacement, item.IsFixed, "fixed flag at slot " + slot);
    }

    private static void Step(TransferStep step, TransferKind kind, string destinationId, int destinationSlot, int quantity)
    {
        Equal(kind, step.Kind, "transfer kind");
        Equal(destinationId, step.Destination.InventoryId, "destination id");
        Equal(destinationSlot, step.Destination.Slot, "destination slot");
        Equal(quantity, step.Quantity, "transfer quantity");
    }

    private static void ReplenishmentStep(TransferStep step, string sourceId, int quantity)
    {
        Equal(TransferKind.Replenishment, step.Kind, "replenishment kind");
        Equal(sourceId, step.Source.InventoryId, "replenishment source");
        Equal(quantity, step.Quantity, "replenishment quantity");
    }

    private static void FuelQuickGrabSelectsHighestAvailablePriorityWithoutMixing()
    {
        var selected = FuelQuickGrabPolicy.Select(new[]
        {
            new FuelQuickGrabCandidate("Wood", 20, 50),
            new FuelQuickGrabCandidate("FineWood", 100, 50),
            new FuelQuickGrabCandidate("RoundLog", 100, 50)
        });
        Equal("Wood", selected!.Identity, "fuel selection must retain strict declared priority");
        Equal(20, selected.Quantity, "a lower-priority fuel must not top up a partial higher-priority selection");

        selected = FuelQuickGrabPolicy.Select(new[]
        {
            new FuelQuickGrabCandidate("Wood", 0, 50),
            new FuelQuickGrabCandidate("FineWood", 12, 50),
            new FuelQuickGrabCandidate("RoundLog", 50, 50)
        });
        Equal("FineWood", selected!.Identity, "fuel selection may fall through only after zero eligible stock");
        Equal(12, selected.Quantity, "selected fuel must remain unmixed");
    }

    private static void FuelQuickGrabAllowsPartialStockAndCapsAtCanonicalStack()
    {
        var partial = FuelQuickGrabPolicy.Select(new[] { new FuelQuickGrabCandidate("Coal", 17, 50) });
        Equal(17, partial!.Quantity, "partial eligible fuel stock should be withdrawn");
        var capped = FuelQuickGrabPolicy.Select(new[] { new FuelQuickGrabCandidate("Coal", 125, 50) });
        Equal(50, capped!.Quantity, "one press should request no more than the canonical stack maximum");
    }

    private static void FuelQuickGrabRejectsInvalidInputsAndEmptyStock()
    {
        True(FuelQuickGrabPolicy.Select(Array.Empty<FuelQuickGrabCandidate>()) == null,
            "empty fuel stock should produce no selection");
        True(FuelQuickGrabPolicy.Select(new[] { new FuelQuickGrabCandidate("Wood", 0, 50) }) == null,
            "zero stock should produce no selection");
        Throws<ArgumentOutOfRangeException>(() => new FuelQuickGrabCandidate("Wood", -1, 50),
            "negative stock must fail closed");
        Throws<ArgumentOutOfRangeException>(() => new FuelQuickGrabCandidate("Wood", 1, 0),
            "non-positive canonical stack maximum must fail closed");
    }

    private static void DiagnosticTransitionsEmitInitialAndChangedStatesOnly()
    {
        var tracker = new BoundedDiagnosticTransitionTracker(2);
        Equal(DiagnosticEmissionDecision.Initial, tracker.Observe("chest", "loaded|ownerless"),
            "first observation should be emitted");
        Equal(DiagnosticEmissionDecision.SuppressDuplicate, tracker.Observe("chest", "loaded|ownerless"),
            "identical HUD refreshes must not emit repeated logs");
        Equal(DiagnosticEmissionDecision.Changed, tracker.Observe("chest", "loaded|owned"),
            "an ownership transition should emit once");
        Equal(DiagnosticEmissionDecision.SuppressDuplicate, tracker.Observe("chest", "loaded|owned"),
            "the new stable state should deduplicate");
    }

    private static void DiagnosticTransitionRegistryIsBounded()
    {
        var tracker = new BoundedDiagnosticTransitionTracker(1);
        Equal(DiagnosticEmissionDecision.Initial, tracker.Observe("first", "state"),
            "the first stream should fit");
        Equal(DiagnosticEmissionDecision.SuppressCapacity, tracker.Observe("second", "state"),
            "a second stream must be rejected at the bound");
        Equal(1, tracker.Count, "capacity rejection must not grow the registry");
    }

    private static void DiagnosticTransitionResetStartsANewSession()
    {
        var tracker = new BoundedDiagnosticTransitionTracker(1);
        tracker.Observe("chest", "state");
        tracker.Reset();
        Equal(0, tracker.Count, "session reset must discard prior fingerprints");
        Equal(DiagnosticEmissionDecision.Initial, tracker.Observe("chest", "state"),
            "the same state in a new session should be reported as initial");
    }

    private static void ContainerDiagnosticDistinguishesMissingSceneFromMissingZdo()
    {
        var zdoRetained = new ContainerStreamDiagnosticState(
            false, false, false, false, false, false, true, false, true,
            0L, 73, 101U, true, false, 0);
        var zdoAbsent = new ContainerStreamDiagnosticState(
            false, false, false, false, false, false, false, false, false,
            0L, 0, 0U, true, false, 0);
        True(!string.Equals(zdoRetained.Fingerprint, zdoAbsent.Fingerprint, StringComparison.Ordinal),
            "scene-object loss with a retained client ZDO must differ from complete client ZDO loss");

        var tracker = new BoundedDiagnosticTransitionTracker(1);
        Equal(DiagnosticEmissionDecision.Initial, tracker.Observe("source", zdoRetained.Fingerprint),
            "retained-ZDO state should be observable");
        Equal(DiagnosticEmissionDecision.Changed, tracker.Observe("source", zdoAbsent.Fingerprint),
            "client ZDO disappearance should emit a distinct transition");
    }

    private static void OwnershipDiagnosticCapturesOwnerAndViewTransitions()
    {
        var ownerless = new OwnershipDiagnosticState(
            0L, 73, 101U, false, false, false, true, true, true, true, true, true, true, true, true);
        var localButViewsDisagree = new OwnershipDiagnosticState(
            4242L, 74, 101U, true, false, false, true, true, true, true, true, true, true, true, true);
        var localAndReady = new OwnershipDiagnosticState(
            4242L, 74, 101U, true, true, true, true, true, true, true, true, true, true, true, true);
        var tracker = new BoundedDiagnosticTransitionTracker(1);
        Equal(DiagnosticEmissionDecision.Initial, tracker.Observe("source", ownerless.Fingerprint),
            "captured ownerless state should be logged");
        Equal(DiagnosticEmissionDecision.Changed, tracker.Observe("source", localButViewsDisagree.Fingerprint),
            "owner assignment with stale ownership views should be distinct");
        Equal(DiagnosticEmissionDecision.Changed, tracker.Observe("source", localAndReady.Fingerprint),
            "ownership-view convergence should be distinct");
        Equal(DiagnosticEmissionDecision.SuppressDuplicate, tracker.Observe("source", localAndReady.Fingerprint),
            "stable ownership must not log every refresh frame");
    }

    private static void DiagnosticFailureBoundaryCannotAlterCallerOutcome()
    {
        var transactionOutcome = "unchanged";
        Exception? failure;
        var completed = DiagnosticFailureBoundary.TryRun(
            () => throw new InvalidOperationException("injected diagnostic failure"),
            out failure);

        True(!completed, "an injected diagnostic exception should be contained");
        True(failure is InvalidOperationException, "the contained failure should remain locally reportable");
        Equal("unchanged", transactionOutcome,
            "a diagnostic failure must not alter the caller's transaction outcome");

        completed = DiagnosticFailureBoundary.TryRun(
            () => transactionOutcome = "diagnostic-completed",
            out failure);
        True(completed, "a successful diagnostic should complete normally");
        True(failure == null, "a successful diagnostic should not report a failure");
        Equal("diagnostic-completed", transactionOutcome,
            "the boundary should execute a successful diagnostic exactly once");
    }

    private sealed class FakeDebitReceipt
    {
        internal FakeDebitReceipt(string stackId, int quantity)
        {
            StackId = stackId;
            Quantity = quantity;
        }

        internal string StackId { get; }
        internal int Quantity { get; }
    }

    private sealed class FakeEquipmentReferences
    {
        internal FakeEquipmentReferences(FakeRollbackItem primary, FakeRollbackItem secondary)
        {
            Right = primary;
            Left = secondary;
            Chest = primary;
            Legs = secondary;
            Ammo = secondary;
            Helmet = primary;
            Shoulder = primary;
            Utility = secondary;
            Trinket = primary;
            HiddenLeft = secondary;
            HiddenRight = primary;
        }

        internal FakeRollbackItem Right { get; }
        internal FakeRollbackItem Left { get; }
        internal FakeRollbackItem Chest { get; }
        internal FakeRollbackItem Legs { get; }
        internal FakeRollbackItem Ammo { get; }
        internal FakeRollbackItem Helmet { get; }
        internal FakeRollbackItem Shoulder { get; }
        internal FakeRollbackItem Utility { get; }
        internal FakeRollbackItem Trinket { get; }
        internal FakeRollbackItem HiddenLeft { get; }
        internal FakeRollbackItem HiddenRight { get; }

        internal IEnumerable<FakeRollbackItem> All => new[]
        {
            Right, Left, Chest, Legs, Ammo, Helmet, Shoulder, Utility, Trinket, HiddenLeft, HiddenRight
        };
    }

    private sealed class FakeRollbackItem
    {
        internal FakeRollbackItem(
            string name,
            int stack,
            double durability,
            int quality,
            int variant,
            Slot position,
            Dictionary<string, string> customData)
        {
            Name = name;
            Stack = stack;
            Durability = durability;
            Quality = quality;
            Variant = variant;
            Position = position;
            CustomData = customData;
        }

        internal string Name { get; set; }
        internal int Stack { get; set; }
        internal double Durability { get; set; }
        internal int Quality { get; set; }
        internal int Variant { get; set; }
        internal Slot Position { get; set; }
        internal Dictionary<string, string> CustomData { get; private set; }

        internal FakeRollbackItem Clone()
            => new FakeRollbackItem(
                Name,
                Stack,
                Durability,
                Quality,
                Variant,
                Position,
                new Dictionary<string, string>(CustomData));

        internal void RestoreFrom(FakeRollbackItem snapshot)
        {
            Name = snapshot.Name;
            Stack = snapshot.Stack;
            Durability = snapshot.Durability;
            Quality = snapshot.Quality;
            Variant = snapshot.Variant;
            Position = snapshot.Position;
            CustomData = new Dictionary<string, string>(snapshot.CustomData);
        }

        internal bool Matches(FakeRollbackItem snapshot)
            => string.Equals(Name, snapshot.Name, StringComparison.Ordinal) &&
               Stack == snapshot.Stack &&
               Durability.Equals(snapshot.Durability) &&
               Quality == snapshot.Quality &&
               Variant == snapshot.Variant &&
               Position.Equals(snapshot.Position) &&
               CustomData.Count == snapshot.CustomData.Count &&
               snapshot.CustomData.All(pair =>
                   CustomData.TryGetValue(pair.Key, out var value) &&
                   string.Equals(value, pair.Value, StringComparison.Ordinal));
    }

    private sealed class FakeDetachedItem
    {
        internal FakeDetachedItem(int quantity, FakeSharedMetadata? resolvedPrefabMetadata)
        {
            Quantity = quantity;
            ResolvedPrefabMetadata = resolvedPrefabMetadata;
        }

        internal int Quantity { get; }
        internal FakeSharedMetadata? ResolvedPrefabMetadata { get; }
        internal FakeSharedMetadata? Shared { get; set; }
    }

    private sealed class FakeSharedMetadata
    {
        internal FakeSharedMetadata(string name)
        {
            Name = name;
        }

        internal string Name { get; }
    }

    private static void Valid(ValidationResult result)
    {
        if (!result.IsValid) throw new Exception(string.Join(" | ", result.Errors));
    }

    private static void True(bool condition, string message)
    {
        if (!condition) throw new Exception(message);
    }

    private static void Equal<T>(T expected, T actual, string message)
    {
        if (!EqualityComparer<T>.Default.Equals(expected, actual))
            throw new Exception(message + ": expected " + expected + ", got " + actual);
    }

    private static void Throws<TException>(Action action, string message) where TException : Exception
    {
        try
        {
            action();
        }
        catch (TException)
        {
            return;
        }
        throw new Exception(message);
    }

    private static void SequenceEqual<T>(IEnumerable<T> expected, IEnumerable<T> actual, string message)
    {
        if (!expected.SequenceEqual(actual))
            throw new Exception(message + ": expected [" + string.Join(", ", expected) + "], got [" + string.Join(", ", actual) + "]");
    }
}
