(() => {
    const root = document.getElementById("adminLicenseSearch");
    if (!root) return;
    const $ = id => document.getElementById(id);
    const state = { statuses: [], categories: [], dosageForms: [], activeIngredients: [], page: 1, pageSize: 25, totalPages: 1 };
    let timer;
    let activeRequest;
    const esc = value => String(value ?? "").replace(/[&<>"']/g, c => ({ "&":"&amp;","<":"&lt;",">":"&gt;",'"':"&quot;","'":"&#39;" })[c]);

    function values(id) { return Array.from($(id).querySelectorAll("input:checked")).map(x => x.value); }
    function facet(id, list, selected, key) {
        $(id).innerHTML = list.length ? list.map(x => `<div class="facet-option">
            <label><input type="checkbox" data-facet="${key}" value="${esc(x.value)}" ${selected.includes(x.value) ? "checked" : ""}><span>${esc(x.value)}</span></label>
            <small>${x.count}</small></div>`).join("") : '<small class="muted">No available options</small>';
    }
    function url() {
        const p = new URLSearchParams();
        if ($("adminSearchQuery").value.trim()) p.set("Query", $("adminSearchQuery").value.trim());
        p.set("SortBy", $("adminSearchSort").value);
        p.set("Page", state.page);
        p.set("PageSize", state.pageSize);
        const statusCodes = { Pending: "0", Approved: "1", Rejected: "-1" };
        state.statuses.forEach(x => p.append("Statuses", statusCodes[x] ?? x));
        state.categories.forEach(x => p.append("Categories", x));
        state.dosageForms.forEach(x => p.append("DosageForms", x));
        state.activeIngredients.forEach(x => p.append("ActiveIngredients", x));
        if ($("adminPriceMin").value !== "") p.set("MinPrice", $("adminPriceMin").value);
        if ($("adminPriceMax").value !== "") p.set("MaxPrice", $("adminPriceMax").value);
        return root.dataset.searchUrl + "?" + p.toString();
    }
    function renderRows(items) {
        $("adminSearchRows").innerHTML = items.map(x => `<tr>
            <td><strong>${esc(x.tradeName)}</strong><span class="d-block muted small">${esc(x.productName)}</span></td>
            <td>${esc(x.licenseCategory)}</td>
            <td><code>${esc(x.registrationNumber)}</code></td>
            <td>${esc(x.licenseStatus)}</td>
            <td>${Number(x.askingPrice).toLocaleString(undefined,{minimumFractionDigits:2,maximumFractionDigits:2})} EGP</td>
            <td>${new Date(x.createdAt).toLocaleDateString()}</td>
            <td><a href="${root.dataset.detailsTemplate.replace("__LICENSE_ID__", encodeURIComponent(x.id))}">View</a></td>
        </tr>`).join("");
        $("adminSearchEmpty").hidden = items.length > 0;
    }
    async function load(clamp = true) {
        activeRequest?.abort();
        activeRequest = new AbortController();
        $("adminSearchLoading").hidden = false;
        try {
            const response = await fetch(url(), { headers: { Accept: "application/json" }, signal: activeRequest.signal });
            if (!response.ok) throw new Error("Search failed");
            const data = await response.json();
            const f = data.facets;
            if (clamp && f.minPrice != null && f.maxPrice != null) {
                const oldMin = $("adminPriceMin").value, oldMax = $("adminPriceMax").value;
                if (oldMin !== "") $("adminPriceMin").value = Math.min(Math.max(Number(oldMin), f.minPrice), f.maxPrice);
                if (oldMax !== "") $("adminPriceMax").value = Math.max(Math.min(Number(oldMax), f.maxPrice), f.minPrice);
                if ($("adminPriceMin").value !== "" && $("adminPriceMax").value !== "" && Number($("adminPriceMin").value) > Number($("adminPriceMax").value)) {
                    $("adminPriceMin").value = f.minPrice; $("adminPriceMax").value = f.maxPrice;
                }
                if (oldMin !== $("adminPriceMin").value || oldMax !== $("adminPriceMax").value) { await load(false); return; }
            }
            $("adminPriceBounds").textContent = f.minPrice == null ? "No prices available" :
                `Available: ${Number(f.minPrice).toLocaleString()} – ${Number(f.maxPrice).toLocaleString()} EGP`;
            ["adminPriceMin","adminPriceMax"].forEach(id => { $(id).min = f.minPrice ?? 0; $(id).max = f.maxPrice ?? 0; });
            facet("adminStatusFacets", f.statuses, state.statuses, "status");
            facet("adminCategoryFacets", f.categories, state.categories, "category");
            facet("adminDosageFacets", f.dosageForms, state.dosageForms, "dosage");
            facet("adminIngredientFacets", f.activeIngredients, state.activeIngredients, "ingredient");
            renderRows(data.items);
            $("adminResultCount").textContent = `${data.totalCount.toLocaleString()} licenses`;
            state.totalPages = Math.max(1, data.totalPages);
            $("adminPageInfo").textContent = `Page ${data.page} of ${state.totalPages}`;
            $("adminPreviousPage").disabled = data.page <= 1;
            $("adminNextPage").disabled = data.page >= state.totalPages;
        } catch (e) {
            if (e.name !== "AbortError") { $("adminResultCount").textContent = "Search is temporarily unavailable."; $("adminSearchRows").innerHTML = ""; }
        } finally { $("adminSearchLoading").hidden = true; }
    }
    function schedule() { state.page = 1; clearTimeout(timer); timer = setTimeout(() => load(), 250); }
    root.addEventListener("change", e => {
        if (e.target.dataset.facet) {
            state.statuses = values("adminStatusFacets");
            state.categories = values("adminCategoryFacets");
            state.dosageForms = values("adminDosageFacets");
            state.activeIngredients = values("adminIngredientFacets");
            schedule();
        }
    });
    $("adminSearchQuery").addEventListener("input", schedule);
    $("adminSearchSort").addEventListener("change", schedule);
    $("adminPriceMin").addEventListener("change", schedule);
    $("adminPriceMax").addEventListener("change", schedule);
    $("adminPreviousPage").addEventListener("click", () => { state.page = Math.max(1,state.page-1); load(false); });
    $("adminNextPage").addEventListener("click", () => { state.page = Math.min(state.totalPages,state.page+1); load(false); });
    $("adminClearFilters").addEventListener("click", () => {
        state.statuses=[]; state.categories=[]; state.dosageForms=[]; state.activeIngredients=[];
        $("adminPriceMin").value=""; $("adminPriceMax").value=""; $("adminSearchQuery").value=""; $("adminSearchSort").value="relevance"; state.page=1; load();
    });
    load();
})();
