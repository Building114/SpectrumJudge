using System;
using System.Collections.Generic;

namespace SpectrumJudge
{
    internal static partial class SettingsGui
    {
        private static readonly Queue<Action> DeferredActions = new Queue<Action>();

        private static bool _deferredActionRunning;
        private static bool _acceptDeferredActions = true;

        internal static void InitializeLifecycle()
        {
            DeferredActions.Clear();
            _deferredActionRunning = false;
            _acceptDeferredActions = true;
            _initialized = false;
            _status = string.Empty;
            ResetPreferencePersistenceState();
            CancelPendingDeleteConfirmation();
        }

        internal static void DrainDeferredActions()
        {
            DrainDeferredActions(32);
        }

        internal static void FlushPendingWork()
        {
            DrainDeferredActions(1024);
            FlushPreferenceSaveIfDue(true);

            // A forced flush is the last chance to persist local preferences
            // before UMM tears down the runtime.  The normal frame path keeps
            // retrying with bounded backoff, but there is no next frame after
            // unload.  Do not let Main report a successful unload while the
            // dirty preference state is still only in memory; leave the UI
            // lifecycle open so UMM can retry the unload after the write
            // problem is fixed.
            if (_preferencesDirty)
            {
                throw new InvalidOperationException(I18n.T("common.settings_have_not_been_written_disk_so"));
            }

            _acceptDeferredActions = false;
            DeferredActions.Clear();
            _initialized = false;
            CancelPendingDeleteConfirmation();
        }

        private static void DrainDeferredActions(int maximumActions)
        {
            if (_deferredActionRunning || DeferredActions.Count == 0 || maximumActions <= 0)
                return;

            _deferredActionRunning = true;
            try
            {
                int remaining = maximumActions;
                while (DeferredActions.Count > 0 && remaining-- > 0)
                {
                    Action action = DeferredActions.Dequeue();
                    if (action == null)
                        continue;

                    try
                    {
                        action();
                    }
                    catch (Exception ex)
                    {
                        _status = I18n.T("common.operation_failed_2") + I18n.Error(ex.Message);
                    }
                }

                if (DeferredActions.Count > 0 && maximumActions >= 1024)
                {
                    DeferredActions.Clear();
                    _status = I18n.T("common.too_many_pending_operations_unprocessed_operations_were");
                }
            }
            finally
            {
                _deferredActionRunning = false;
            }
        }

        private static void DeferUiAction(Action action)
        {
            if (_acceptDeferredActions && action != null)
                DeferredActions.Enqueue(action);
        }
    }
}
