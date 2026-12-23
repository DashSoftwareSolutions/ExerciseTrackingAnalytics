/**
 * Activities Sync Modal
 * Corresponding HTML is in partial `_StravaActivitySyncModalPartial.cshtml`
 */
class StravaActivitiesSyncModal {
    constructor(syncCompleteOkButtonCallback = () => { }, noButtonCallback = () => { }) {
        this.stravaSyncCheckCookieName = 'last-strava-sync-check';

        this.syncCompleteOkButtonCallback = syncCompleteOkButtonCallback ?? (() => { });
        this.noButtonCallback = noButtonCallback ?? (() => { });

        this.rootElement = document.getElementById('activities_sync_modal');
        this.bodyElement = document.getElementById('activities_sync_modal--body');
        this.yesNoButtonsContainer = document.getElementById('activities_sync_modal--yes_no_buttons_container');
        this.okButtonContainer = document.getElementById('activities_sync_modal--ok_button_container');
        this.yesButton = document.getElementById('activities_sync_modal--yes_button');
        this.noButton = document.getElementById('activities_sync_modal--no_button');
        this.okButton = document.getElementById('activities_sync_modal--ok_button');

        this.yesButton.addEventListener('click', (e) => {
            e.preventDefault();
            Cookies.set(this.stravaSyncCheckCookieName, new Date().toJSON());
            console.log('Exercise Tracking Analytics: Syncing recent Strava activities...');
            this.bodyElement.innerText = 'Checking for recent activities...';
            this.yesButton.disabled = true;
            this.noButton.disabled = true;

            fetch('/api/strava-activity-sync', {
                method: 'POST',
                headers: {
                    'Accept': 'application/json',
                    'Content-Type': 'application/json'
                }
            })
                .then(async (response) => {
                    console.log(`Exercise Tracking Analytics: Recent Activities Sync API Call Response Status: ${response.status} ${response.statusText}`);
                    const jsonResult = await response.json();
                    console.log('Exercise Tracking Analytics: Recent Activities Sync API Call Response JSON Data:', jsonResult);

                    if (response.ok) {
                        this.bodyElement.innerText = (jsonResult && jsonResult.message) ?
                            jsonResult.message :
                            'Recent activity check complete.';
                    } else {
                        this.bodyElement.innerText = (jsonResult && jsonResult.message) ?
                            jsonResult.message :
                            'We were unable to sync recent Strava Activities due to an unexpected system error.';
                    }

                    this.yesNoButtonsContainer.style.display = 'none';
                    this.okButtonContainer.style.display = 'block';
                });
        });

        this.noButton.addEventListener('click', (e) => {
            e.preventDefault();
            Cookies.set(this.stravaSyncCheckCookieName, new Date().toJSON());

            if (typeof (this.noButtonCallback) === 'function') {
                this.noButtonCallback();
            }
        });

        this.okButton.addEventListener('click', (e) => {
            e.preventDefault();

            if (typeof (this.syncCompleteOkButtonCallback) === 'function') {
                this.syncCompleteOkButtonCallback();
            }
        });
    }

    getLastCheckCookie() {
        return Cookies.get(this.stravaSyncCheckCookieName);
    }

    hasLastCheckCookie() {
        return !!(Cookies.get(this.stravaSyncCheckCookieName));
    }

    open() {
        const bootstrapModal = new bootstrap.Modal(this.rootElement);
        bootstrapModal.show();
    }
}

// Gets a message to show the user from an unsuccessful API response
async function getErrorMessage(response) {
    const defaultMessage = 'Something went wrong.  Please try again.';

    try {
        const problem = await response.json();
        const validationErrors = Object.values(problem.errors ?? {}).flat();
        return validationErrors.length ? validationErrors.join(' ') : problem.detail ?? defaultMessage;
    } catch {
        return defaultMessage;
    }
}

const poundsFormatter = new Intl.NumberFormat('en-US', { minimumFractionDigits: 1, maximumFractionDigits: 1, style: 'unit', unit: 'pound' });

// Formats the headline numbers of an /api/weight response, or returns null if there are no weigh-ins
function formatWeightSummary({ entries, goals, changeInPounds, poundsToGoal }) {
    if (entries.length === 0) {
        return null;
    }

    const formatShortDate = (isoDate) => luxon.DateTime.fromISO(isoDate).toLocaleString({ month: 'short', day: 'numeric' }, { locale: 'en-US' });
    const currentGoal = goals.at(-1);
    let toGoal = 'No goal set';

    if (currentGoal) {
        toGoal = poundsToGoal === 0 ?
            'Reached!' :
            `${poundsFormatter.format(Math.abs(poundsToGoal))} to ${poundsToGoal < 0 ? 'lose' : 'gain'}`;
    }

    return {
        current: poundsFormatter.format(entries.at(-1).weightInPounds),
        currentDate: formatShortDate(entries.at(-1).date),
        change: `${changeInPounds > 0 ? '+' : ''}${poundsFormatter.format(changeInPounds)}`,
        firstDate: formatShortDate(entries[0].date),
        goalLabel: currentGoal?.targetDate ?
            `Goal (by ${luxon.DateTime.fromISO(currentGoal.targetDate).toLocaleString(luxon.DateTime.DATE_MED, { locale: 'en-US' })})` :
            'Goal',
        goal: currentGoal ? poundsFormatter.format(currentGoal.targetWeightInPounds) : '–',
        toGoal,
    };
}

// Formats the statistics of a period from an /api/activity-statistics response
const formatExerciseStatistics = (() => {
    const locale = 'en-US'; // TODO: Make it user-selectable / settable by preferences, etc.
    const measurementSystem = 'UnitedStates'; // choices are UnitedStates and MetricSystem.  TODO: Make it so user can choose?
    const twoDecimals = { minimumFractionDigits: 2, maximumFractionDigits: 2, roundingMode: 'floor', style: 'unit' };
    const distanceFormatter = new Intl.NumberFormat(locale, { ...twoDecimals, unit: 'mile' }); // TODO: Make the units dependent on `measurementSystem`
    const speedFormatter = new Intl.NumberFormat(locale, { ...twoDecimals, unit: 'mile-per-hour' });
    const numberFormatter = new Intl.NumberFormat(locale);
    const calorieFormatter = new Intl.NumberFormat(locale, { maximumFractionDigits: 0 });

    return (statistics) => ({
        numActivities: numberFormatter.format(statistics.numActivities),
        totalDistance: distanceFormatter.format(statistics.totalDistance[measurementSystem].amount),
        totalMovingTime: statistics.totalMovingTime,
        averageSpeed: speedFormatter.format(statistics.averageSpeed[measurementSystem]?.amount ?? 0),
        averageDistancePerDay: distanceFormatter.format(statistics.averageDistancePerDay[measurementSystem]?.amount ?? 0),
        totalCalories: calorieFormatter.format(statistics.totalCalories),
    });
})();
