(function () {
    const rows = Array.from(document.querySelectorAll(".station-row"));
    if (rows.length === 0) return;

    const summaryPanel = document.getElementById("journeySummaryPanel");
    const paymentPanel = document.getElementById("paymentPanel");
    const paymentConfirmPanel = document.getElementById("paymentConfirmPanel");
    const eticketPanel = document.getElementById("eticketPanel");

    const confirmRouteText = document.getElementById("confirmRouteText");
    const confirmRouteFare = document.getElementById("confirmRouteFare");
    const confirmPaymentMethodName = document.getElementById("confirmPaymentMethodName");
    const btnCancelPayment = document.getElementById("btnCancelPayment");
    const btnConfirmPay = document.getElementById("btnConfirmPay");
    const paymentErrorBox = document.getElementById("paymentErrorBox");

    let sourceRow = null;
    let destRow = null;
    let selectedPayment = null;

    // Fare calculation configuration loaded from server appsettings (FareSettings)
    const routeList = document.getElementById("stationRouteList");
    const parsedMinFare = parseFloat(routeList?.dataset.minFare);
    const parsedPerKmRate = parseFloat(routeList?.dataset.perKmRate);
    const MINIMUM_FARE = Number.isFinite(parsedMinFare) ? parsedMinFare : 20;
    const PER_KM_RATE = Number.isFinite(parsedPerKmRate) ? parsedPerKmRate : 5;

    function calculateFareByDistance(diffKm) {
        const absKm = Math.abs(diffKm);
        if (absKm <= 0) return 0;

        const rawFare = MINIMUM_FARE + (absKm * PER_KM_RATE);
        return Math.ceil(rawFare / 10) * 10; // Round up to the nearest 10
    }

    function toBanglaNumber(num) {
        const bnDigits = ["০", "১", "২", "৩", "৪", "৫", "৬", "৭", "৮", "৯"];
        return String(num).replace(/\d/g, d => bnDigits[d]);
    }

    function showOnlyPanel(activePanel) {
        [summaryPanel, paymentPanel, paymentConfirmPanel, eticketPanel].forEach(panel => {
            if (!panel) return;
            panel.classList.toggle("d-none", panel !== activePanel);
        });
    }

    function showSummaryPanel() {
        showOnlyPanel(summaryPanel);
    }

    function showPaymentPanel() {
        showOnlyPanel(paymentPanel);
    }

    function showPaymentConfirmPanel() {
        if (paymentErrorBox) {
            paymentErrorBox.textContent = "";
            paymentErrorBox.classList.add("d-none");
        }
        showOnlyPanel(paymentConfirmPanel);
    }

    function showEticketPanel() {
        showOnlyPanel(eticketPanel);
    }

    function resetUI() {
        sourceRow = null;
        destRow = null;
        selectedPayment = null;

        showSummaryPanel();

        // Clear selection badges and fare pills from all station rows
        rows.forEach(r => {
            r.classList.remove("is-source", "is-dest", "is-between", "is-segment-active");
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
        const srcIdx = parseInt(sourceRow.dataset.index, 10);
        const dstIdx = destRow ? parseInt(destRow.dataset.index, 10) : null;
        const minIdx = dstIdx !== null ? Math.min(srcIdx, dstIdx) : null;
        const maxIdx = dstIdx !== null ? Math.max(srcIdx, dstIdx) : null;

        rows.forEach(r => {
            const pill = r.querySelector(".station-status-pill");
            const farePill = r.querySelector(".fare-pill");
            const idx = parseInt(r.dataset.index, 10);

            r.classList.remove("is-source", "is-dest", "is-between", "is-segment-active");
            if (pill) pill.textContent = "";
            if (farePill) {
                farePill.textContent = "";
                farePill.style.display = "none";
            }

            if (minIdx !== null && maxIdx !== null && idx >= minIdx && idx < maxIdx) {
                r.classList.add("is-segment-active");
            }

            if (r === sourceRow) {
                r.classList.add("is-source");
                if (pill) pill.textContent = "শুরু";
            } else if (r === destRow) {
                r.classList.add("is-dest");
                if (pill) pill.textContent = "গন্তব্য";
            } else {
                if (minIdx !== null && maxIdx !== null && idx > minIdx && idx < maxIdx) {
                    r.classList.add("is-between");
                }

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
            const fareAmount = calculateFareByDistance(dstDist - srcDist);
            const fareBangla = `৳ ${toBanglaNumber(fareAmount)}`;

            selectedPayment = {
                originStationId: parseInt(sourceRow.dataset.id, 10),
                destinationStationId: parseInt(destRow.dataset.id, 10),
                fareAmount: fareAmount,
                paymentMethod: paymentMethodInt,
                paymentMethodName: paymentMethodName,
                originNameBn: sourceRow.dataset.nameBn,
                destNameBn: destRow.dataset.nameBn,
                fareBangla: fareBangla
            };

            if (confirmRouteText) {
                confirmRouteText.textContent = `${selectedPayment.originNameBn} → ${selectedPayment.destNameBn}`;
            }
            if (confirmRouteFare) {
                confirmRouteFare.textContent = fareBangla;
            }
            if (confirmPaymentMethodName) {
                confirmPaymentMethodName.textContent = paymentMethodName;
            }
            if (btnConfirmPay) {
                btnConfirmPay.textContent = `${fareBangla} পরিশোধ করুন`;
                btnConfirmPay.disabled = false;
            }
            if (btnCancelPayment) {
                btnCancelPayment.disabled = false;
            }

            showPaymentConfirmPanel();
        });
    });

    // Cancel payment confirmation and return to payment method selection
    if (btnCancelPayment) {
        btnCancelPayment.addEventListener("click", function () {
            showPaymentPanel();
        });
    }

    // Confirm payment, save booking to Booktickets, and display E-Ticket
    if (btnConfirmPay) {
        btnConfirmPay.addEventListener("click", async function () {
            if (!selectedPayment) return;

            const bookUrl = paymentConfirmPanel?.dataset.bookUrl || "/BookTickets/Book";
            const originalLabel = `${selectedPayment.fareBangla} পরিশোধ করুন`;

            if (paymentErrorBox) {
                paymentErrorBox.textContent = "";
                paymentErrorBox.classList.add("d-none");
            }

            btnConfirmPay.disabled = true;
            btnConfirmPay.textContent = "অপেক্ষা করুন...";
            if (btnCancelPayment) btnCancelPayment.disabled = true;

            try {
                const response = await fetch(bookUrl, {
                    method: "POST",
                    headers: {
                        "Content-Type": "application/json"
                    },
                    body: JSON.stringify({
                        originStationId: selectedPayment.originStationId,
                        destinationStationId: selectedPayment.destinationStationId,
                        fareAmount: selectedPayment.fareAmount,
                        paymentMethod: selectedPayment.paymentMethod
                    })
                });

                const data = await response.json().catch(() => null);

                if (!response.ok || !data) {
                    const errMsg = data?.message || "Payment could not be completed. Please try again.";
                    throw new Error(errMsg);
                }

                const originText = data.originStationNameBn || selectedPayment.originNameBn;
                const destText = data.destinationStationNameBn || selectedPayment.destNameBn;
                const fareText = `৳ ${toBanglaNumber(data.fareAmount ?? selectedPayment.fareAmount)}`;

                document.getElementById("ticketSuccessMessage").textContent =
                    `✓ ${data.message || "পেমেন্ট সফল হয়েছে। আপনার টিকিট তৈরি হয়েছে।"}`;
                document.getElementById("ticketOrigin").textContent = originText;
                document.getElementById("ticketDest").textContent = destText;
                document.getElementById("ticketFare").textContent = fareText;
                document.getElementById("ticketCode").textContent = data.ticketCode || "";

                showEticketPanel();
            } catch (err) {
                if (paymentErrorBox) {
                    paymentErrorBox.textContent = err.message || "Payment could not be completed.";
                    paymentErrorBox.classList.remove("d-none");
                }
                btnConfirmPay.disabled = false;
                btnConfirmPay.textContent = originalLabel;
                if (btnCancelPayment) btnCancelPayment.disabled = false;
            }
        });
    }

    // Print ticket
    const btnPrintTicket = document.getElementById("btnPrintTicket");
    if (btnPrintTicket) {
        
        btnPrintTicket.addEventListener("click", function () {
            console.log("print");
            // window.print();
        });
    }

    // Book a new ticket
    const btnNewTicket = document.getElementById("btnNewTicket");
    if (btnNewTicket) {
        btnNewTicket.addEventListener("click", resetUI);
    }
})();