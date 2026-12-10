(function () {
    const rows = Array.from(document.querySelectorAll(".station-row"));
    if (rows.length === 0) return;

    const summaryPanel = document.getElementById("journeySummaryPanel");
    const paymentPanel = document.getElementById("paymentPanel");

    let sourceRow = null;
    let destRow = null;

    // Fare calculation configuration (adjust according to your pricing rules)
    const BASE_FARE = 20;
    const PER_KM_RATE = 5;

    function calculateFareByDistance(diffKm) {
        const absKm = Math.abs(diffKm);
        if (absKm <= 0) return 0;

        const rawFare = BASE_FARE + (absKm * PER_KM_RATE);
        return Math.ceil(rawFare / 10) * 10; // Round up to the nearest 5
    }

    function toBanglaNumber(num) {
        const bnDigits = ["০", "১", "২", "৩", "৪", "৫", "৬", "৭", "৮", "৯"];
        return String(num).replace(/\d/g, d => bnDigits[d]);
    }

    function showSummaryPanel() {
        if (paymentPanel) paymentPanel.classList.add("d-none");
        if (summaryPanel) summaryPanel.classList.remove("d-none");
    }

    function showPaymentPanel() {
        if (summaryPanel) summaryPanel.classList.add("d-none");
        if (paymentPanel) paymentPanel.classList.remove("d-none");
    }

    function resetUI() {
        sourceRow = null;
        destRow = null;

        showSummaryPanel();

        // Clear selection badges and fare pills from all station rows
        rows.forEach(r => {
            r.classList.remove("is-source", "is-dest");
            const pill = r.querySelector(".station-status-pill");
            const farePill = r.querySelector(".fare-pill");

            if (pill) pill.textContent = "";
            if (farePill) {
                farePill.textContent = "";
                farePill.style.display = "none";
            }
        });

        // Reset journey summary fields
        document.getElementById("summarySource").textContent = "—";

        const destEl = document.getElementById("summaryDest");
        destEl.textContent = "বেছে নিন...";
        destEl.classList.add("text-muted");

        document.getElementById("summaryDirection").textContent = "—";
        document.getElementById("summaryMiddle").textContent = "—";
        document.getElementById("summaryTotalFare").innerHTML =
            '<span style="display:inline-block;width:28px;height:3px;background:#0b6b43;vertical-align:middle;"></span>';

        const payBtn = document.getElementById("btnPayRoute");
        payBtn.disabled = true;
        payBtn.classList.remove("ready");
    }

    function updateFaresFromSource() {
        if (!sourceRow) return;

        const srcDist = parseFloat(sourceRow.dataset.distance) || 0;

        rows.forEach(r => {
            const pill = r.querySelector(".station-status-pill");
            const farePill = r.querySelector(".fare-pill");

            r.classList.remove("is-source", "is-dest");
            if (pill) pill.textContent = "";
            if (farePill) {
                farePill.textContent = "";
                farePill.style.display = "none";
            }

            if (r === sourceRow) {
                r.classList.add("is-source");
                if (pill) pill.textContent = "শুরু";
            } else if (r === destRow) {
                r.classList.add("is-dest");
                if (pill) pill.textContent = "গন্তব্য";
            } else {
                const targetDist = parseFloat(r.dataset.distance) || 0;
                const fare = calculateFareByDistance(targetDist - srcDist);
                if (farePill) {
                    farePill.textContent = `৳ ${toBanglaNumber(fare)}`;
                    farePill.style.display = "inline-block";
                }
            }
        });
    }

    function updateSummary() {
        const payBtn = document.getElementById("btnPayRoute");
        const destEl = document.getElementById("summaryDest");

        if (!sourceRow) {
            resetUI();
            return;
        }

        document.getElementById("summarySource").textContent = sourceRow.dataset.nameBn;

        // Source is selected, waiting for destination
        if (!destRow) {
            destEl.textContent = "বেছে নিন...";
            destEl.classList.add("text-muted");
            document.getElementById("summaryDirection").textContent = "—";
            document.getElementById("summaryMiddle").textContent = "—";
            document.getElementById("summaryTotalFare").innerHTML =
                '<span style="display:inline-block;width:28px;height:3px;background:#0b6b43;vertical-align:middle;"></span>';
            payBtn.disabled = true;
            payBtn.classList.remove("ready");
            return;
        }

        // Both source and destination are selected
        destEl.textContent = destRow.dataset.nameBn;
        destEl.classList.remove("text-muted");

        const srcIdx = parseInt(sourceRow.dataset.index, 10);
        const dstIdx = parseInt(destRow.dataset.index, 10);
        const srcDist = parseFloat(sourceRow.dataset.distance) || 0;
        const dstDist = parseFloat(destRow.dataset.distance) || 0;

        const firstStationBn = rows[0]?.dataset.nameBn || "";
        const lastStationBn = rows[rows.length - 1]?.dataset.nameBn || "";

        let directionText = "—";
        if (dstIdx > srcIdx) {
            directionText = `${lastStationBn}-এর দিকে`;
        } else if (dstIdx < srcIdx) {
            directionText = `${firstStationBn}-এর দিকে`;
        }

        const middleCount = Math.max(0, Math.abs(dstIdx - srcIdx) - 1);
        const totalFare = calculateFareByDistance(dstDist - srcDist);

        document.getElementById("summaryDirection").textContent = directionText;
        document.getElementById("summaryMiddle").textContent =
            middleCount === 0 ? "নেই" : `${toBanglaNumber(middleCount)} টি`;
        document.getElementById("summaryTotalFare").textContent = `৳ ${toBanglaNumber(totalFare)}`;

        payBtn.disabled = false;
        payBtn.classList.add("ready");
    }

    // Handle station click: first click sets source, subsequent click sets destination
    rows.forEach(row => {
        row.addEventListener("click", function () {
            showSummaryPanel();

            if (!sourceRow) {
                sourceRow = this;
                destRow = null;
                updateFaresFromSource();
                updateSummary();
                return;
            }

            // Clicking the current source station again resets selection
            if (this === sourceRow) {
                resetUI();
                return;
            }

            destRow = this;
            updateFaresFromSource();
            updateSummary();
        });
    });

    // Reset button handler
    document.getElementById("btnResetRoute").addEventListener("click", resetUI);

    // Open payment card panel with selected route and fare
    document.getElementById("btnPayRoute").addEventListener("click", function () {
        if (!sourceRow || !destRow) return;

        document.getElementById("payRouteText").textContent =
            `${sourceRow.dataset.nameBn} → ${destRow.dataset.nameBn}`;
        document.getElementById("payRouteFare").textContent =
            document.getElementById("summaryTotalFare").textContent;

        showPaymentPanel();
    });

    // Return from payment card back to journey summary panel
    document.getElementById("btnBackToSummary").addEventListener("click", showSummaryPanel);

    // Handle Enum-backed payment method selection (bKash / Nagad)
    document.querySelectorAll(".payment-option-btn").forEach(btn => {
        btn.addEventListener("click", function () {
            if (!sourceRow || !destRow) return;

            const paymentMethodInt = parseInt(this.dataset.paymentValue, 10);
            const paymentMethodName = this.dataset.paymentName;
            const srcDist = parseFloat(sourceRow.dataset.distance) || 0;
            const dstDist = parseFloat(destRow.dataset.distance) || 0;

            const payload = {
                sourceStationId: parseInt(sourceRow.dataset.id, 10),
                destinationStationId: parseInt(destRow.dataset.id, 10),
                fare: calculateFareByDistance(dstDist - srcDist),
                paymentMethod: paymentMethodInt
            };

            console.log("Selected Payment Method:", paymentMethodName, payload);

            // Send payload to your backend endpoint here using fetch() or form submission
        });
    });
})();