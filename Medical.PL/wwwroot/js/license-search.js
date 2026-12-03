(() => {
    const root = document.getElementById("licenseSearchApp");
    if (!root) return;

    const searchUrl = root.dataset.searchUrl;
    const detailsTemplate = root.dataset.detailsTemplate;
    const queryInput = document.getElementById("licenseSearchQuery");
    const sortInput = document.getElementById("licenseSearchSort");
    const minInput = document.getElementById("priceMin");
    const maxInput = document.getElementById("priceMax");
    const countLabel = document.getElementById("searchResultCount");
    const loading = document.getElementById("searchLoading");
    const results = document.getElementById("licenseSearchResults");
    const empty = document.getElementById("licenseSearchEmpty");
    const pageInfo = document.getElementById("searchPageInfo");
    const previous = document.getElementById("previousSearchPage");
    const next = document.getElementById("nextSearchPage");

    const state = { categories: [], dosageForms: [], activeIngredients: [], page: 1, pageSize: 12, totalPages: 1 };
    let debounceHandle;
    let abortController;
    let lastBounds = { min: null, max: null };

    const escapeHtml = value => String(value ?? "").replace(/[&<>"']/g, char => ({
        "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;"
    })[char]);

    function selectedValues(containerId) {
        return Array.from(document.querySelectorAll("#" + containerId + " input:checked")).map(x => x.value);
    }

    function renderFacet(containerId, values, selected, group) {
        const container = document.getElementById(containerId);
        container.innerHTML = values.length ? values.map(item => {
            const checked = selected.includes(item.value) ? "checked" : "";
            return `<div class="facet-option">
                <label><input type="checkbox" value="${escapeHtml(item.value)}" data-facet="${group}" ${checked}>
                <span>${escapeHtml(item.value)}</span></label><small>${item.count}</small>
            </div>`;
        }).join("") : '<small class="muted">No available options</small>';
    }

    function renderResults(items) {
        results.innerHTML = items.map(item => `<div class="col-12 col-md-6">
            <article class="lic-card position-relative">
                <span class="tag">${escapeHtml(item.licenseCategory)}</span>
                <h3>${escapeHtml(item.productName)}</h3>
                <p class="mb-1">Trade name: ${escapeHtml(item.tradeName)}</p>
                <p class="muted mb-1">Listed by ${escapeHtml(item.ownerUserName)}</p>
                <p class="muted mb-1">Registration: ${escapeHtml(item.registrationNumber)}</p>
                <p class="price">${Number(item.askingPrice).toLocaleString(undefined, {minimumFractionDigits: 2, maximumFractionDigits: 2})} EGP</p>
                <a class="stretched-link" href="${detailsTemplate.replace("__LICENSE_ID__", encodeURIComponent(item.id))}">View license</a>
            </article>
        </div>`).join("");
        empty.hidden = items.length !== 0;
    }

    function buildUrl() {
        const params = new URLSearchParams();
        if (queryInput.value.trim()) params.set("Query", queryInput.value.trim());
        if (sortInput.value) params.set("SortBy", sortInput.value);
        params.set("Page", state.page);
        params.set("PageSize", state.pageSize);
        state.categories.forEach(value => params.append("Categories", value));
        state.dosageForms.forEach(value => params.append("DosageForms", value));
        state.activeIngredients.forEach(value => params.append("ActiveIngredients", value));
        if (minInput.value !== "") params.set("MinPrice", minInput.value);
        if (maxInput.value !== "") params.set("MaxPrice", maxInput.value);
        return searchUrl + "?" + params.toString();
    }

    async function loadResults(clampPrice = true) {
        abortController?.abort();
        abortController = new AbortController();
        loading.hidden = false;
        try {
            const response = await fetch(buildUrl(), {
                headers: { "Accept": "application/json" },
                signal: abortController.signal
            });
            if (!response.ok) throw new Error("Search request failed.");
            const data = await response.json();
            const bounds = data.facets;
            lastBounds = { min: bounds.minPrice, max: bounds.maxPrice };

            if (clampPrice && bounds.minPrice != null && bounds.maxPrice != null) {
                const oldMin = minInput.value;
                const oldMax = maxInput.value;
                if (oldMin !== "") minInput.value = Math.min(Math.max(Number(oldMin), bounds.minPrice), bounds.maxPrice);
                if (oldMax !== "") maxInput.value = Math.max(Math.min(Number(oldMax), bounds.maxPrice), bounds.minPrice);
                if (minInput.value !== "" && maxInput.value !== "" && Number(minInput.value) > Number(maxInput.value)) {
                    minInput.value = bounds.minPrice;
                    maxInput.value = bounds.maxPrice;
                }
                if (oldMin !== minInput.value || oldMax !== maxInput.value) {
                    await loadResults(false);
                    return;
                }
            }

            if (bounds.minPrice != null && bounds.maxPrice != null) {
                minInput.min = bounds.minPrice;
                minInput.max = bounds.maxPrice;
                maxInput.min = bounds.minPrice;
                maxInput.max = bounds.maxPrice;
                document.getElementById("priceBounds").textContent =
                    `Available range: ${Number(bounds.minPrice).toLocaleString()} – ${Number(bounds.maxPrice).toLocaleString()} EGP`;
            } else {
                document.getElementById("priceBounds").textContent = "No prices available";
            }

            renderFacet("categoryFacets", bounds.categories, state.categories, "category");
            renderFacet("dosageFacets", bounds.dosageForms, state.dosageForms, "dosage");
            renderFacet("ingredientFacets", bounds.activeIngredients, state.activeIngredients, "ingredient");
            renderResults(data.items);
            countLabel.textContent = `${data.totalCount.toLocaleString()} ${data.totalCount === 1 ? "license" : "licenses"}`;
            state.totalPages = Math.max(1, data.totalPages);
            pageInfo.textContent = `Page ${data.page} of ${state.totalPages}`;
            previous.disabled = data.page <= 1;
            next.disabled = data.page >= state.totalPages;
        } catch (error) {
            if (error.name !== "AbortError") {
                countLabel.textContent = "Search is temporarily unavailable.";
                results.innerHTML = "";
                empty.hidden = false;
            }
        } finally {
            loading.hidden = true;
        }
    }

    function scheduleSearch(resetPage = true) {
        if (resetPage) state.page = 1;
        clearTimeout(debounceHandle);
        debounceHandle = setTimeout(() => loadResults(), 250);
    }

    root.addEventListener("change", event => {
        const facet = event.target.dataset.facet;
        if (facet) {
            state.categories = selectedValues("categoryFacets");
            state.dosageForms = selectedValues("dosageFacets");
            state.activeIngredients = selectedValues("ingredientFacets");
            scheduleSearch();
        }
        if (event.target === sortInput) scheduleSearch();
    });

    queryInput.addEventListener("input", () => scheduleSearch());
    sortInput.addEventListener("change", () => scheduleSearch());
    minInput.addEventListener("change", () => scheduleSearch());
    maxInput.addEventListener("change", () => scheduleSearch());
    previous.addEventListener("click", () => { state.page = Math.max(1, state.page - 1); loadResults(false); });
    next.addEventListener("click", () => { state.page = Math.min(state.totalPages, state.page + 1); loadResults(false); });

    document.getElementById("clearSearchFilters").addEventListener("click", () => {
        state.categories = [];
        state.dosageForms = [];
        state.activeIngredients = [];
        minInput.value = "";
        maxInput.value = "";
        sortInput.value = "relevance";
        state.page = 1;
        queryInput.value = "";
        loadResults();
    });

    loadResults();
})();
