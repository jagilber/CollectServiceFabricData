# Testing & Quality Improvement Roadmap

Status: Active (Phase 2 in progress)

Owner: jagilber

Last Updated: 2026-11-18

## Goals

Establish sustainable, high-confidence test & quality framework for CollectSFData enabling safe refactors, feature velocity, and reliability.

## Success Metrics

- Progressive code coverage thresholds (core logic): 50% → 70% → 85%+
- <5% flaky test rate over rolling 30 days
- Zero secret tokens/keys in logs or saved configs (automated grep gate)
- Mutation score (core) ≥65% by Phase 5
- Time to add new ingestion type reduced (qualitative dev feedback)

## Phase Plan

| Phase | Focus | Deliverables | Target Coverage | Status |
| ------- | ------- | ------------- | ----------------- | -------- |
| 0 | Baseline setup | Test infra, initial unit tests (time, file type, table naming), coverage reporting | ~10-15% | ✅ Complete |
| 1 | Testability baseline | Test-only time and filesystem adapters; production decomposition deferred | 25-35% | Baseline complete |
| 2 | Core Logic | Validation tests, merge precedence, golden-file parser fixtures | 40-50% | 🔄 In Progress |
| 3 | Integration Harness | Azurite setup, Kusto stub, E2E CLI happy/empty/error | 55-65% | Pending |
| 4 | Concurrency & Reliability | Replace CustomTaskManager, cancellation & timeout tests | 65-75% | Pending |
| 5 | Performance & Mutation | Benchmarks, Stryker, hotspot optimizations | 70-80% | Pending |
| 6 | Security & Hardening | Secret redaction, threat model checklist | 75-85% | Pending |
| 7 | Legacy Rationalization | TFM review (drop net462?), simplify conditionals | 80-85% | Pending |
| 8 | Governance & Polish | Analyzer enforcement, docs, contributor test guidelines | 85%+ | Pending |

## Baseline Checklist (Phase 0)

- [x] Add test project `CollectSFData.Tests` targeting net48 and net8.0
- [x] Cover time parsing, table-name normalization, and file type parsing
- [x] Configure Coverlet collection and TRX results through shared runsettings
- [x] Run both test targets sequentially in Release in GitHub CI
- [x] Retain test results and coverage artifacts on successful and failed CI runs
- [ ] Add generated coverage reports, measured baselines, and thresholds
- [ ] Add automated secret-redaction regression coverage

## Risk Register

| Risk | Impact | Mitigation |
| ------ | -------- | ------------ |
| Static singletons limit test isolation | Slows test adoption | Introduce seam interfaces early (Phase 1) |
| Custom scheduler complexity | Flaky concurrency tests | Replace with channels workers (Phase 4) |
| Large refactor churn | Merge conflicts | Short-lived incremental PRs per phase |
| Legacy TFMs blocking APIs | Limits modernization | Evaluate usage metrics before removal |

## Test Strategy Summary

See prior analysis for detailed rationale. Key layers: unit (pure logic), integration (local Azurite + stubs), E2E CLI, performance, mutation, security redaction.

## Progress Log

| Date | Phase | Change | Author |
| ------ | ------- | -------- | -------- |
| 2025-09-11 | 0 | Roadmap file created, test project scaffolded | (fill) |
| 2025-09-11 | 0 | Multi-target framework support (net462;net48;net6.0;net8.0) | (fill) |
| 2025-09-11 | 0 | Initial ConfigurationOptions unit tests (time parsing, file type, table naming) | (fill) |
| 2025-09-11 | 0→1 | Tests passing on modern frameworks (net6.0, net8.0); legacy signing issue identified | (fill) |
| 2025-09-11 | 1 | Implemented dependency injection pattern with ITimeProvider and IFileSystemAbstraction | (fill) |
| 2025-09-11 | 1 | Created TestableConfigurationOptions wrapper for dependency injection testing | (fill) |
| 2025-09-11 | 1 | Added Moq-based testing with mocked dependencies, 12 tests passing on modern frameworks | (fill) |
| 2025-09-11 | 1 | Phase 1 complete: Added test project to solution, ready for Phase 2 core logic expansion | (fill) |

## Current Status (2026-11-18)

- Branch `feature/test-project` and upstream PR #185 contain the test baseline.
- Local Release validation passes 104 tests on net48 and 104 on net8.0, with none skipped.
- The shipped library still targets net462, net48, net6.0, and net8.0; tests cover one runtime from each family.
- Time and filesystem adapters are test-only helpers, not production dependency-injection abstractions.
- Time parser and range checks exercise the production implementation with explicit UTC offsets, invalid inputs, and equal/reversed ranges.
- The UTC CI failure was caused by exact-string mocks of local timestamp normalization, not production timestamp parsing.
- Shared runsettings auto-detect the runtime, disable parallelism, collect coverage, and reject runs that discover no tests.
- GitHub CI validation and upstream merge status must be checked on PR #185; local results alone do not prove delivery.
- Coverage percentages have not been established by the phase table; those values are targets, not measured results.

## Next Steps

1. Require green hosted CI and maintainer review for the baseline PR.
2. Measure coverage and prioritize untested production branches rather than test-only adapters.
3. Add local integration and CLI happy/empty/error scenarios in Phase 3.
4. Add secret-redaction regression tests before claiming security coverage.

---

This document is the authoritative plan; update table & log on each material change.
