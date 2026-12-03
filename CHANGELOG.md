## [26.4.1](https://github.com/informatievlaanderen/grar-common/compare/v26.4.0...v26.4.1) (2026-12-03)


### Bug Fixes

* **oslo:** PostInfo to Postinfo ([f8d59d0](https://github.com/informatievlaanderen/grar-common/commit/f8d59d05c1202ae03881db649dee9a9d4323ba18))

# [26.4.0](https://github.com/informatievlaanderen/grar-common/compare/v26.3.0...v26.4.0) (2026-12-01)


### Features

* refactor oslo linked classes ([928d475](https://github.com/informatievlaanderen/grar-common/commit/928d47594c529e35e90e0334be9f47fc7660a656))

# [26.3.0](https://github.com/informatievlaanderen/grar-common/compare/v26.2.0...v26.3.0) (2026-11-30)


### Features

* add overload to ensure lambert with a validop ([c67d5b1](https://github.com/informatievlaanderen/grar-common/commit/c67d5b1cd99774999ba465a36b2ecec209dd9a63))

# [26.2.0](https://github.com/informatievlaanderen/grar-common/compare/v26.1.0...v26.2.0) (2026-09-10)


### Features

* **changefeed:** make niscodes optional ([faa4031](https://github.com/informatievlaanderen/grar-common/commit/faa4031268497c74fe782a682fc213d8d080223d))

# [26.1.0](https://github.com/informatievlaanderen/grar-common/compare/v26.0.0...v26.1.0) (2026-09-03)


### Features

* **oslo:** add snapshotmanager overload matchhashonly ([9bb699f](https://github.com/informatievlaanderen/grar-common/commit/9bb699f3af2f9929355a9b4c407befa68845ee6c))

# [26.0.0](https://github.com/informatievlaanderen/grar-common/compare/v25.9.4...v26.0.0) (2026-08-21)


### Bug Fixes

* **changefeed:** transaction issues for update cache ([126aeac](https://github.com/informatievlaanderen/grar-common/commit/126aeac48577d65e6c97ad6694e5a00f9bbe18f9))


### BREAKING CHANGES

* **changefeed:** CheckToUpdateCacheAsync is replaced by MarkCompletedPageAsync
We now commit once the page is complete + 1. Where before we committed on the page complete.

## [25.9.4](https://github.com/informatievlaanderen/grar-common/compare/v25.9.3...v25.9.4) (2026-08-18)


### Bug Fixes

* **oslo:** add gebouwgeometriemethode ([d4f25cb](https://github.com/informatievlaanderen/grar-common/commit/d4f25cbb7678a865d76aede4bf522ada7aeff46f))

## [25.9.3](https://github.com/informatievlaanderen/grar-common/compare/v25.9.2...v25.9.3) (2026-08-18)


### Bug Fixes

* **oslo:** add namespaces ([fbba39e](https://github.com/informatievlaanderen/grar-common/commit/fbba39e3c7ba37b6b12df0c2f89fee81f0a46ca3))

## [25.9.2](https://github.com/informatievlaanderen/grar-common/compare/v25.9.1...v25.9.2) (2026-08-18)


### Bug Fixes

* **oslo:** change detail string to Uri ([c5799c5](https://github.com/informatievlaanderen/grar-common/commit/c5799c508f09a392b90aff6417b18842dda6cfce))

## [25.9.1](https://github.com/informatievlaanderen/grar-common/compare/v25.9.0...v25.9.1) (2026-08-17)


### Bug Fixes

* **oslo:** add ctors gebouw/eenheid + perceel ([69dd566](https://github.com/informatievlaanderen/grar-common/commit/69dd566e9d7eead8aa5ab23ba55a040328308fcf))

# [25.9.0](https://github.com/informatievlaanderen/grar-common/compare/v25.8.2...v25.9.0) (2026-08-17)


### Features

* **oslo:** add gebouw/eenheid + perceel oslo types ([aa08ed3](https://github.com/informatievlaanderen/grar-common/commit/aa08ed36462a429e9492ba0b04a6a7bb3efc1610))

## [25.8.2](https://github.com/informatievlaanderen/grar-common/compare/v25.8.1...v25.8.2) (2026-08-06)


### Bug Fixes

* **oslo:** AdresHeeftGemeentenaam contract ([bfd6304](https://github.com/informatievlaanderen/grar-common/commit/bfd63041809adcbe5deed09b7e08e0bee0d70beb))

## [25.8.1](https://github.com/informatievlaanderen/grar-common/compare/v25.8.0...v25.8.1) (2026-08-06)


### Bug Fixes

* **oslo:** correct heeftGemeentenaam + add docs ([3f138a4](https://github.com/informatievlaanderen/grar-common/commit/3f138a4ae8304270072123be4c0e8e22a6406ac7))

# [25.8.0](https://github.com/informatievlaanderen/grar-common/compare/v25.7.0...v25.8.0) (2026-08-03)


### Features

* **edit:** add polygon validator methods lambert 2008 + mark obsolete old ones ([9190e64](https://github.com/informatievlaanderen/grar-common/commit/9190e642d906397d0fcd1578b3e574fda1dcfca8))

# [25.7.0](https://github.com/informatievlaanderen/grar-common/compare/v25.6.0...v25.7.0) (2026-07-31)


### Features

* **edit:** add point validator to handle lambert2008 ([4038dbe](https://github.com/informatievlaanderen/grar-common/commit/4038dbe1a3fc10f5a57d35a60e838671c4ca4e2d))

# [25.6.0](https://github.com/informatievlaanderen/grar-common/compare/v25.5.0...v25.6.0) (2026-07-29)


### Features

* **oslo:** add gebouw/eenheid/perceel status + gefunctie ([74e0277](https://github.com/informatievlaanderen/grar-common/commit/74e02773a150714be8443f28835145e4eba0cbf3))

# [25.5.0](https://github.com/informatievlaanderen/grar-common/compare/v25.4.2...v25.5.0) (2026-07-27)


### Features

* **common:** add optional coordinate precision to ConvertToGml ([c7e5e53](https://github.com/informatievlaanderen/grar-common/commit/c7e5e535b51aadcd46ed80394cf09d9cda532368))

## [25.4.2](https://github.com/informatievlaanderen/grar-common/compare/v25.4.1...v25.4.2) (2026-07-24)


### Bug Fixes

* **changefeed:** interface to reflect service change ([4295869](https://github.com/informatievlaanderen/grar-common/commit/4295869511092baba71badea52b88171d83a6e03))

## [25.4.1](https://github.com/informatievlaanderen/grar-common/compare/v25.4.0...v25.4.1) (2026-07-24)

# [25.4.0](https://github.com/informatievlaanderen/grar-common/compare/v25.3.1...v25.4.0) (2026-07-24)


### Features

* **oslo:** add geometriemethode + specificatie namespace ([6c84d1b](https://github.com/informatievlaanderen/grar-common/commit/6c84d1bc428b9d36af8aa77e982f80d4a1d58edc))

## [25.3.1](https://github.com/informatievlaanderen/grar-common/compare/v25.3.0...v25.3.1) (2026-07-24)

# [25.3.0](https://github.com/informatievlaanderen/grar-common/compare/v25.2.2...v25.3.0) (2026-07-23)


### Features

* **oslo:** rename status objects to avoid swagger conflicts ([4013fbf](https://github.com/informatievlaanderen/grar-common/commit/4013fbf5e4f96fa720ebf1ad060d1c5da7401521))

## [25.2.2](https://github.com/informatievlaanderen/grar-common/compare/v25.2.1...v25.2.2) (2026-07-23)


### Bug Fixes

* **oslo:** PostinfoStatus namespace formatting ([64f0980](https://github.com/informatievlaanderen/grar-common/commit/64f0980009286c6880ace2ba02d72825241009f4))

## [25.2.1](https://github.com/informatievlaanderen/grar-common/compare/v25.2.0...v25.2.1) (2026-07-15)


### Bug Fixes

* **oslo:** required properties for statuses ([50c3208](https://github.com/informatievlaanderen/grar-common/commit/50c32082ddfef1f4f4ad1c3ddc6faae6cd30904c))

# [25.2.0](https://github.com/informatievlaanderen/grar-common/compare/v25.1.0...v25.2.0) (2026-07-15)


### Features

* **oslo:** add status namespaces ([40b2868](https://github.com/informatievlaanderen/grar-common/commit/40b286870520f7b59154053578bda1adb0804d7e))

# [25.1.0](https://github.com/informatievlaanderen/grar-common/compare/v25.0.0...v25.1.0) (2026-07-15)


### Features

* **oslo:** add new models for address registries ([235cce9](https://github.com/informatievlaanderen/grar-common/commit/235cce9107700df00021772f3201ac001f1421e6))

# [25.0.0](https://github.com/informatievlaanderen/grar-common/compare/v24.4.1...v25.0.0) (2026-07-13)


### Code Refactoring

* **changefeed:** remove Id from contract and use subject instead ([dbd0ad8](https://github.com/informatievlaanderen/grar-common/commit/dbd0ad8b90840d6ee9e3d9b8d46862d10e5d14cd))


### BREAKING CHANGES

* **changefeed:** The Id property has been removed from the contract, use Subject from CloudEvent instead.

## [24.4.1](https://github.com/informatievlaanderen/grar-common/compare/v24.4.0...v24.4.1) (2026-06-25)


### Bug Fixes

* **contracts:** rename corrected to changed ([8e3e81a](https://github.com/informatievlaanderen/grar-common/commit/8e3e81aea737242abf67abd521cd84cdba8c67f3))

# [24.4.0](https://github.com/informatievlaanderen/grar-common/compare/v24.3.0...v24.4.0) (2026-06-25)


### Features

* **contracts:** add lambert08 contracts ([663a34f](https://github.com/informatievlaanderen/grar-common/commit/663a34ffe1ee0b578a29b75516a6276f31f67ec3))

# [24.3.0](https://github.com/informatievlaanderen/grar-common/compare/v24.2.0...v24.3.0) (2026-06-19)


### Features

* add LineString to Gml writer ([57ca4fa](https://github.com/informatievlaanderen/grar-common/commit/57ca4fa1105cc17f8af68cfa5287395ae2e042bf))

# [24.2.0](https://github.com/informatievlaanderen/grar-common/compare/v24.1.0...v24.2.0) (2026-06-19)


### Features

* **oslo:** add ongelijkgrondsekruising and gelijkgrondsekruising namespace ([656b807](https://github.com/informatievlaanderen/grar-common/commit/656b80702e6783f65c18d93cb416febb7c8eb503))

# [24.1.0](https://github.com/informatievlaanderen/grar-common/compare/v24.0.0...v24.1.0) (2026-06-05)


### Features

* update api package ([b1d11ee](https://github.com/informatievlaanderen/grar-common/commit/b1d11ee3c188a21b0e65d7f73105629a26e72163))

# [24.0.0](https://github.com/informatievlaanderen/grar-common/compare/v23.0.0...v24.0.0) (2026-06-04)


### Code Refactoring

* update packages + refactor obsolete code ([5edf811](https://github.com/informatievlaanderen/grar-common/commit/5edf81116b14d1ba93c6c6127c16bbebafe1c5a0))


### BREAKING CHANGES

* remove use of IActionContextAccessor

# [23.0.0](https://github.com/informatievlaanderen/grar-common/compare/v22.11.0...v23.0.0) (2026-06-04)


### Features

* update packages + upgrade to dotnet 10 ([667a253](https://github.com/informatievlaanderen/grar-common/commit/667a253570f8a6c9f3f27105c637d1bd4add30a3))


### BREAKING CHANGES

* update to dotnet 10

# [22.11.0](https://github.com/informatievlaanderen/grar-common/compare/v22.10.0...v22.11.0) (2026-05-04)


### Features

* **crs:** add rounding to Lambert08 ([2ef094b](https://github.com/informatievlaanderen/grar-common/commit/2ef094bbb0a317918d93bd4bf11433dc27fc4091))

# [22.10.0](https://github.com/informatievlaanderen/grar-common/compare/v22.9.0...v22.10.0) (2026-04-03)


### Features

* **crstransformer:** bump assets to 1.0.0 ([694935d](https://github.com/informatievlaanderen/grar-common/commit/694935db45f5a188c08f3d9f1239376f394dbe32))

# [22.9.0](https://github.com/informatievlaanderen/grar-common/compare/v22.8.1...v22.9.0) (2026-04-02)


### Features

* **changefeed:** add IsCacheEnabled ([71d7893](https://github.com/informatievlaanderen/grar-common/commit/71d789339917d1c94ba98e58d549ea581d2d5627))

## [22.8.1](https://github.com/informatievlaanderen/grar-common/compare/v22.8.0...v22.8.1) (2026-03-20)


### Bug Fixes

* use default https as it was before ([1844e07](https://github.com/informatievlaanderen/grar-common/commit/1844e07baf1537b3f311d59867e3306798b9dbf3))

# [22.8.0](https://github.com/informatievlaanderen/grar-common/compare/v22.7.0...v22.8.0) (2026-03-02)


### Features

* add lambert08 support transform + NTS functions ([f9d962e](https://github.com/informatievlaanderen/grar-common/commit/f9d962e9972066b4b186c19224be4bf38254622e))

# [22.7.0](https://github.com/informatievlaanderen/grar-common/compare/v22.6.0...v22.7.0) (2026-02-01)


### Features

* add Oslo namepaces ([b50d129](https://github.com/informatievlaanderen/grar-common/commit/b50d129ebe76b15a0ed273666162e9e38c422ec3))

# [22.6.0](https://github.com/informatievlaanderen/grar-common/compare/v22.5.0...v22.6.0) (2026-01-28)


### Features

* add FeedPositieRespone ([cf2b926](https://github.com/informatievlaanderen/grar-common/commit/cf2b92626fa5d971a7b7c92153637c663b1184cf))

# [22.5.0](https://github.com/informatievlaanderen/grar-common/compare/v22.4.0...v22.5.0) (2026-01-26)


### Features

* add feed package ([982b795](https://github.com/informatievlaanderen/grar-common/commit/982b79547bae385011dd9c973c883446b662a82d))

# [22.4.0](https://github.com/informatievlaanderen/grar-common/compare/v22.3.0...v22.4.0) (2026-01-07)


### Features

* **oslo:** add extensions to write GML in oslo ([f6b89b6](https://github.com/informatievlaanderen/grar-common/commit/f6b89b653edeb0117a9fa76eea747f8596c4d1a6))

# [22.3.0](https://github.com/informatievlaanderen/grar-common/compare/v22.2.0...v22.3.0) (2025-11-18)


### Features

* add Link contract ([eec8b5f](https://github.com/informatievlaanderen/grar-common/commit/eec8b5f8b2b42753e52d69037e5586ebb8fcd25f))

# [22.2.0](https://github.com/informatievlaanderen/grar-common/compare/v22.1.1...v22.2.0) (2025-09-08)


### Features

* add GML validator for point and polygon ([02f5f08](https://github.com/informatievlaanderen/grar-common/commit/02f5f08f843457d4bb788f6da6cd16338926cf23))

## [22.1.1](https://github.com/informatievlaanderen/grar-common/compare/v22.1.0...v22.1.1) (2025-07-15)


### Bug Fixes

* **contract:** add NisCode to MunicipalityWasRemoved ([3649c93](https://github.com/informatievlaanderen/grar-common/commit/3649c93ed42a75117026e8e30944e7444a85c169))

# [22.1.0](https://github.com/informatievlaanderen/grar-common/compare/v22.0.0...v22.1.0) (2025-07-15)


### Features

* **contracts:** add Municipality & PostalInfoWasRemoved ([d159bea](https://github.com/informatievlaanderen/grar-common/commit/d159bea8d9b70741ca24c18f97feefdd27107c62))

# [22.0.0](https://github.com/informatievlaanderen/grar-common/compare/v21.16.0...v22.0.0) (2025-04-09)


### Code Refactoring

* use renovate and nuget + update pipeline ([963fc7f](https://github.com/informatievlaanderen/grar-common/commit/963fc7fee6709c2a3f60fbd153a4da51f0caac20))


### BREAKING CHANGES

* update to dotnet 9

# [21.16.0](https://github.com/informatievlaanderen/grar-common/compare/v21.15.0...v21.16.0) (2025-02-11)


### Features

* add AddressBoxNumbersWereCorrected contract ([6e9dfca](https://github.com/informatievlaanderen/grar-common/commit/6e9dfca38026d65deacf9c2080ac15c66a164230))

# [21.15.0](https://github.com/informatievlaanderen/grar-common/compare/v21.14.1...v21.15.0) (2024-11-19)


### Features

* **contract:** add MunicipalityNisCodeWasChanged for StreetName ([aea45e1](https://github.com/informatievlaanderen/grar-common/commit/aea45e1e6e46f2e1c6e800f8331868a46edd87a0))

## [21.14.1](https://github.com/informatievlaanderen/grar-common/compare/v21.14.0...v21.14.1) (2024-07-30)


### Bug Fixes

* new address persistent local id should be nullable for address municipality merger events ([d6fde15](https://github.com/informatievlaanderen/grar-common/commit/d6fde151dadb474860bd5006147619e41f70d040))

# [21.14.0](https://github.com/informatievlaanderen/grar-common/compare/v21.13.0...v21.14.0) (2024-07-23)


### Features

* add ParcelAddressWasReplacedBecauseOfMunicipalityMerger ([1189a14](https://github.com/informatievlaanderen/grar-common/commit/1189a14d47c4efaf922af1fb97c7e190c06343e2))

# [21.13.0](https://github.com/informatievlaanderen/grar-common/compare/v21.12.0...v21.13.0) (2024-07-23)


### Features

* BuildingUnitAddressWasReplacedBecauseOfMunicipalityMerger ([bb7d9f7](https://github.com/informatievlaanderen/grar-common/commit/bb7d9f74ee3b419e6f440e93103bdb78cb72ece8))

# [21.12.0](https://github.com/informatievlaanderen/grar-common/compare/v21.11.0...v21.12.0) (2024-07-23)


### Features

* add AddressWasProposedForMunicipalityMerger ([6d88389](https://github.com/informatievlaanderen/grar-common/commit/6d88389497d90e37f67ef7dbe5adf23a4bb1e6ba))
* add DesiredStatus to StreetNameWasProposedForMunicipalityMerger ([df969dd](https://github.com/informatievlaanderen/grar-common/commit/df969dd5c75f0f0640e0de458467111b380e545c))

# [21.11.0](https://github.com/informatievlaanderen/grar-common/compare/v21.10.0...v21.11.0) (2024-07-23)


### Features

* add AddressRegistry municipality merger events ([a99594d](https://github.com/informatievlaanderen/grar-common/commit/a99594dca75588d8411832bdc0c830543e54eed5))

# [21.10.0](https://github.com/informatievlaanderen/grar-common/compare/v21.9.0...v21.10.0) (2024-07-15)


### Features

* **contracts:** add postal municipalitywasrelinked contract ([a3a79a4](https://github.com/informatievlaanderen/grar-common/commit/a3a79a4a4068660f368ca1d3dda8de5921922240))

# [21.9.0](https://github.com/informatievlaanderen/grar-common/compare/v21.8.0...v21.9.0) (2024-07-11)


### Features

* **contracts:** add streetname municipality events ([e7fc57d](https://github.com/informatievlaanderen/grar-common/commit/e7fc57d44bee3fbd10b6110081a5361fbc6bad0e))

# [21.8.0](https://github.com/informatievlaanderen/grar-common/compare/v21.7.0...v21.8.0) (2024-07-05)


### Features

* **contracts:** add municipalitywasmerged ([ab35720](https://github.com/informatievlaanderen/grar-common/commit/ab35720a6ff646d06b93265acb044f04011433be))

# [21.7.0](https://github.com/informatievlaanderen/grar-common/compare/v21.6.0...v21.7.0) (2024-05-22)


### Features

* add BuildingBuildingUnitsAddressesWereReaddressed ([db01330](https://github.com/informatievlaanderen/grar-common/commit/db013302a6491e79271f4846df5079711f60b543))

# [21.6.0](https://github.com/informatievlaanderen/grar-common/compare/v21.5.0...v21.6.0) (2024-05-17)


### Features

* add ParcelAddressesWereReaddressed ([551e1e0](https://github.com/informatievlaanderen/grar-common/commit/551e1e0dd9b9899ed8681d0916c6e3f6d3fbab22))

# [21.5.0](https://github.com/informatievlaanderen/grar-common/compare/v21.4.0...v21.5.0) (2024-05-14)


### Features

* **contracts:** add streetname was readdressed ([66bfd9d](https://github.com/informatievlaanderen/grar-common/commit/66bfd9d3316811e988ca880053211faf6516d7a0))

# [21.4.0](https://github.com/informatievlaanderen/grar-common/compare/v21.3.0...v21.4.0) (2024-05-06)


### Features

* remove AggregateSource and NodaTime depenedencies ([32b1218](https://github.com/informatievlaanderen/grar-common/commit/32b12188661950785eacdaccc504d56112179cb0))

# [21.3.0](https://github.com/informatievlaanderen/grar-common/compare/v21.2.0...v21.3.0) (2024-04-25)


### Features

* add AddressRemovalWasCorrected ([dfb7f64](https://github.com/informatievlaanderen/grar-common/commit/dfb7f64abd95df777b2bf3718e4f97cb36b9477e))

# [21.2.0](https://github.com/informatievlaanderen/grar-common/compare/v21.1.0...v21.2.0) (2024-04-10)


### Features

* add contracts for moving BuildingUnit ([aa0271c](https://github.com/informatievlaanderen/grar-common/commit/aa0271c5a4e195e40a23e0ad877c7b7f90a194b5))

# [21.1.0](https://github.com/informatievlaanderen/grar-common/compare/v21.0.0...v21.1.0) (2024-03-20)


### Features

* add validopfactory for GML reader ([2b2fc8a](https://github.com/informatievlaanderen/grar-common/commit/2b2fc8a5ac72ee6a3ace60fd69f886ef153b75f3))

# [21.0.0](https://github.com/informatievlaanderen/grar-common/compare/v20.6.1...v21.0.0) (2024-03-13)


### Features

* move to dotnet 8.0.2 ([8b46d64](https://github.com/informatievlaanderen/grar-common/commit/8b46d64c13519b524ec7d6f110b4c96dbf2c8a2d))


### BREAKING CHANGES

* move to dotnet 8.0.2 and remove Be.Vlaanderen.Basisregisters.GrAr.Import.Processing.Serilog.LoggerConfigurationExtensions

## [20.6.1](https://github.com/informatievlaanderen/grar-common/compare/v20.6.0...v20.6.1) (2023-11-30)


### Bug Fixes

* mulitsurface serialization ([6581842](https://github.com/informatievlaanderen/grar-common/commit/6581842698a245622bb505ac6ef38b771d881801))

# [20.6.0](https://github.com/informatievlaanderen/grar-common/compare/v20.5.1...v20.6.0) (2023-11-27)


### Features

* add streetname was renamed ([5d34db4](https://github.com/informatievlaanderen/grar-common/commit/5d34db418f0bbff989d175a846e2247c67aa04cc))
* duplicate region filter ([0fbc3f6](https://github.com/informatievlaanderen/grar-common/commit/0fbc3f6ffb507c63efc459e62922fff67c5c3f21))

## [20.5.1](https://github.com/informatievlaanderen/grar-common/compare/v20.5.0...v20.5.1) (2023-10-04)


### Bug Fixes

* GebouwDetailGebouweenheid Status should be enum ([4e5a3e2](https://github.com/informatievlaanderen/grar-common/commit/4e5a3e2aea31a5fc3911b18bd962fa121dfc2501))

# [20.5.0](https://github.com/informatievlaanderen/grar-common/compare/v20.4.0...v20.5.0) (2023-10-03)


### Bug Fixes

* Revert "feat: add status to bu detail" ([e7a03e7](https://github.com/informatievlaanderen/grar-common/commit/e7a03e751288e808d23f171e6e30cd080121acfa))


### Features

* add status to GebouwDetailGebouweenheid ([345b599](https://github.com/informatievlaanderen/grar-common/commit/345b599eb8fe8fc3b68515a9a00b22c271488723))

# [20.4.0](https://github.com/informatievlaanderen/grar-common/compare/v20.3.1...v20.4.0) (2023-10-02)


### Features

* add status to bu detail ([e645213](https://github.com/informatievlaanderen/grar-common/commit/e6452137f818dc23d6d30499e54fd310498c3b8c))

## [20.3.1](https://github.com/informatievlaanderen/grar-common/compare/v20.3.0...v20.3.1) (2023-08-01)


### Bug Fixes

* ParcelRetirementWasCorrected to ParcelWasCorrectedFromRetiredToRealized ([0839203](https://github.com/informatievlaanderen/grar-common/commit/0839203f9dff4853c81cece9fa14f6645ef217f1))

# [20.3.0](https://github.com/informatievlaanderen/grar-common/compare/v20.2.0...v20.3.0) (2023-08-01)


### Features

* add ParcelRetirementWasCorrected ([820e5e4](https://github.com/informatievlaanderen/grar-common/commit/820e5e4ce5b69475aa9f7c033bb9bfb03b572747))

# [20.2.0](https://github.com/informatievlaanderen/grar-common/compare/v20.1.0...v20.2.0) (2023-07-13)


### Features

* add notifications lib ([036b5f7](https://github.com/informatievlaanderen/grar-common/commit/036b5f799a3ebca16fc18b6c05cf088dbf2e9c87))

# [20.1.0](https://github.com/informatievlaanderen/grar-common/compare/v20.0.0...v20.1.0) (2023-07-10)


### Features

* add contracts for parcel retired & geometry changed ([3ccedde](https://github.com/informatievlaanderen/grar-common/commit/3ccedde360c2823b6a2ea3970ec43bf304338b5a))

# [20.0.0](https://github.com/informatievlaanderen/grar-common/compare/v19.3.0...v20.0.0) (2023-07-05)


### Features

* add geometry extensions to convert to gml ([3c80a41](https://github.com/informatievlaanderen/grar-common/commit/3c80a410fffd4fa1b68b2140d832b992ee1c9afb))


### BREAKING CHANGES

* moved GeometryCoordinates from Legacy to Common

# [19.3.0](https://github.com/informatievlaanderen/grar-common/compare/v19.2.0...v19.3.0) (2023-07-04)


### Features

* add parcel was imported + changes in parcel was migrated ([3e26ffe](https://github.com/informatievlaanderen/grar-common/commit/3e26ffe66548f034f3066227f293e0c32af647db))

# [19.2.0](https://github.com/informatievlaanderen/grar-common/compare/v19.1.0...v19.2.0) (2023-06-29)


### Features

* add building was merged contracts ([43422b2](https://github.com/informatievlaanderen/grar-common/commit/43422b2dd1e8ff1a1218cd659db42ca2f8ff7965))

# [19.1.0](https://github.com/informatievlaanderen/grar-common/compare/v19.0.0...v19.1.0) (2023-06-01)


### Features

* add GeoJSONMultiLineString / GeoJSONLineString WR-725 ([bda37fc](https://github.com/informatievlaanderen/grar-common/commit/bda37fcdd222cc535999de00fe0b5c0c8324b090))

# [19.0.0](https://github.com/informatievlaanderen/grar-common/compare/v18.16.0...v19.0.0) (2023-05-10)


### Features

* change isnapshotmanager interface to accept eventhash ([a847d55](https://github.com/informatievlaanderen/grar-common/commit/a847d55cfae46d256f416de4768000070c26b802))


### BREAKING CHANGES

* Add event hash as an extra parameter to ISnapshotManager FindMatchingSnapshot
method

# [18.16.0](https://github.com/informatievlaanderen/grar-common/compare/v18.15.0...v18.16.0) (2023-05-02)


### Features

* add buildingMeasurementChanged ([9854a39](https://github.com/informatievlaanderen/grar-common/commit/9854a39721b2ebf28d20d82f5caf4473c4ae98a0))

# [18.15.0](https://github.com/informatievlaanderen/grar-common/compare/v18.14.1...v18.15.0) (2023-05-02)


### Features

* add BuildingMeasurementWasCorrected ([a643ff1](https://github.com/informatievlaanderen/grar-common/commit/a643ff102339b0c9b5c94db77215bf25e4209f44))

## [18.14.1](https://github.com/informatievlaanderen/grar-common/compare/v18.14.0...v18.14.1) (2023-04-28)


### Bug Fixes

* extend BuildingWasMeasured with building units ([113c76a](https://github.com/informatievlaanderen/grar-common/commit/113c76a43ed167ccecac58f3de1948b4c3da3c79))

# [18.14.0](https://github.com/informatievlaanderen/grar-common/compare/v18.13.0...v18.14.0) (2023-04-27)


### Bug Fixes

* use new findovocodeclaim ([c8e88ad](https://github.com/informatievlaanderen/grar-common/commit/c8e88ad3d6deee2a8570027ef8d7dde5897fdc18))


### Features

* building was measured ([0b83bf7](https://github.com/informatievlaanderen/grar-common/commit/0b83bf7a39cb04e4ae901dfeef557408d5bf23c9))

# [18.13.0](https://github.com/informatievlaanderen/grar-common/compare/v18.12.0...v18.13.0) (2023-04-26)


### Features

* add buildingWasDemolished contract ([43d8eac](https://github.com/informatievlaanderen/grar-common/commit/43d8eacf8b4046e7a0b3cf80b3b5d080b3bb48cc))

# [18.12.0](https://github.com/informatievlaanderen/grar-common/compare/v18.11.0...v18.12.0) (2023-04-25)


### Features

* add UnplannedBuildingWasRealizedAndMeasured and BuildingGeometryWasImportedFromGrb ([f543ad1](https://github.com/informatievlaanderen/grar-common/commit/f543ad1ff3967053530bff6f48e2b675a86992b0))

# [18.11.0](https://github.com/informatievlaanderen/grar-common/compare/v18.10.0...v18.11.0) (2023-04-24)


### Features

* expand application enum with grb ([f9d2bd2](https://github.com/informatievlaanderen/grar-common/commit/f9d2bd29f644740f56427911d1cba819b2e39364))

# [18.10.0](https://github.com/informatievlaanderen/grar-common/compare/v18.9.7...v18.10.0) (2023-04-21)


### Bug Fixes

* paket template provenance acmidm ([43cc51b](https://github.com/informatievlaanderen/grar-common/commit/43cc51b7ca844b83d189d5a6dc826600c0818b26))


### Features

* update acm idm ([68b603e](https://github.com/informatievlaanderen/grar-common/commit/68b603e25260767bc118a6115a80b59a22083732))

## [18.9.7](https://github.com/informatievlaanderen/grar-common/compare/v18.9.6...v18.9.7) (2023-04-18)


### Bug Fixes

* bump build ([dba51a7](https://github.com/informatievlaanderen/grar-common/commit/dba51a7b41416cd1e0c641a09899e92c05b0bcf4))

## [18.9.6](https://github.com/informatievlaanderen/grar-common/compare/v18.9.5...v18.9.6) (2023-04-12)


### Bug Fixes

* ci use basisregisters-vlaanderen user ([998ce09](https://github.com/informatievlaanderen/grar-common/commit/998ce09caee7032ab40305c1f21dd46a832cac33))

## [18.9.5](https://github.com/informatievlaanderen/grar-common/compare/v18.9.4...v18.9.5) (2023-04-12)


### Bug Fixes

* bump to trigger build ([92a0f16](https://github.com/informatievlaanderen/grar-common/commit/92a0f16ac75a091f494415c2a55b0a71f59bbc9d))

## [18.9.4](https://github.com/informatievlaanderen/grar-common/compare/v18.9.3...v18.9.4) (2023-04-12)


### Bug Fixes

* only expose edit contract GebouweenheidFunctie NietGekend ([d8249f3](https://github.com/informatievlaanderen/grar-common/commit/d8249f3d68eaf0851596d8ee81f6be2a46a978f1))

## [18.9.3](https://github.com/informatievlaanderen/grar-common/compare/v18.9.2...v18.9.3) (2023-04-11)


### Bug Fixes

* remove addressPersistentLocalIds from buildingUnitRemovalWasCorrected event ([e8e6d47](https://github.com/informatievlaanderen/grar-common/commit/e8e6d476e1a904d1e2673122bd700c6dd70086b3))

## [18.9.2](https://github.com/informatievlaanderen/grar-common/compare/v18.9.1...v18.9.2) (2023-04-11)


### Bug Fixes

* bump to trigger build ([a014fdd](https://github.com/informatievlaanderen/grar-common/commit/a014fdd9f5353de05cd6c34042a4d4482ee1f479))

## [18.9.1](https://github.com/informatievlaanderen/grar-common/compare/v18.9.0...v18.9.1) (2023-04-11)


### Bug Fixes

* building and parcel readdressed events ([37ffba8](https://github.com/informatievlaanderen/grar-common/commit/37ffba84b06b55a294b92a5a884f9ff2e3cc0a6b))

# [18.9.0](https://github.com/informatievlaanderen/grar-common/compare/v18.8.0...v18.9.0) (2023-04-07)


### Features

* add ParcelAddressWasReplacedBecauseAddressWasReaddressed ([760e70b](https://github.com/informatievlaanderen/grar-common/commit/760e70b25b4fd374583277101c3a48f2f92a20c7))

# [18.8.0](https://github.com/informatievlaanderen/grar-common/compare/v18.7.3...v18.8.0) (2023-04-07)


### Features

* add BuildingUnitAddressAttachmentWasReplacedBecauseAddressWasReaddressed ([0ad2f2c](https://github.com/informatievlaanderen/grar-common/commit/0ad2f2cfd7b15e5f2cb5639711d1958d674a357b))

## [18.7.3](https://github.com/informatievlaanderen/grar-common/compare/v18.7.2...v18.7.3) (2023-04-07)


### Bug Fixes

* add AddressHouseNumberWasReplacedBecauseOfReaddress constructor ([016f0a8](https://github.com/informatievlaanderen/grar-common/commit/016f0a8263e95d23a399eb3212f5fbc1720773a7))

## [18.7.2](https://github.com/informatievlaanderen/grar-common/compare/v18.7.1...v18.7.2) (2023-04-07)


### Bug Fixes

* make event provenance readonly ([cf7f7d9](https://github.com/informatievlaanderen/grar-common/commit/cf7f7d949e6ce169226a0cff1fa26fbc46511e7b))

## [18.7.1](https://github.com/informatievlaanderen/grar-common/compare/v18.7.0...v18.7.1) (2023-04-07)


### Bug Fixes

* correct ReaddressedAddressData ([361be13](https://github.com/informatievlaanderen/grar-common/commit/361be13701715346eb8b6372f2fff32f530cb46b))

# [18.7.0](https://github.com/informatievlaanderen/grar-common/compare/v18.6.0...v18.7.0) (2023-04-07)


### Bug Fixes

* StreetNameWasReaddressed to AddressHouseNumberWasReaddressed ([f6930dd](https://github.com/informatievlaanderen/grar-common/commit/f6930dd88901f951181fa1d0a9b1667b9050cf0e))


### Features

* add AddressHouseNumberWasReplacedBecauseOfReaddress ([034974e](https://github.com/informatievlaanderen/grar-common/commit/034974e9492ea0b2aebb8d29f6a23775f1d1f7bb))

# [18.6.0](https://github.com/informatievlaanderen/grar-common/compare/v18.5.1...v18.6.0) (2023-04-05)


### Features

* bump acm-idm package ([e43e549](https://github.com/informatievlaanderen/grar-common/commit/e43e54911417c88fc30bd5cde2291a591053e2ed))

## [18.5.1](https://github.com/informatievlaanderen/grar-common/compare/v18.5.0...v18.5.1) (2023-04-05)


### Bug Fixes

* rename to StreetNameWasReaddressed ([785582d](https://github.com/informatievlaanderen/grar-common/commit/785582d5182e51143cf871c4ef0621c41c2b1ce9))

# [18.5.0](https://github.com/informatievlaanderen/grar-common/compare/v18.4.0...v18.5.0) (2023-04-05)


### Features

* add AddressWasReaddressed ([f490acf](https://github.com/informatievlaanderen/grar-common/commit/f490acfe524cd6dde2680981d3eb6e0342c6e791))

# [18.4.0](https://github.com/informatievlaanderen/grar-common/compare/v18.3.0...v18.4.0) (2023-03-13)


### Features

* add StreetNameNamesWereChanged ([59daad8](https://github.com/informatievlaanderen/grar-common/commit/59daad8285367ad56a141a5af18caa669f325490))

# [18.3.0](https://github.com/informatievlaanderen/grar-common/compare/v18.2.0...v18.3.0) (2023-03-13)


### Features

* bump api ([8a1ac48](https://github.com/informatievlaanderen/grar-common/commit/8a1ac4862251c9dbd0b53488c159582a3d0525da))

# [18.2.0](https://github.com/informatievlaanderen/grar-common/compare/v18.1.1...v18.2.0) (2023-03-03)


### Features

* add addresswasremovedbecausestreetnamewasremoved ([1aca661](https://github.com/informatievlaanderen/grar-common/commit/1aca6614a1f9040b13072ea9be3148466c2c5650))

## [18.1.1](https://github.com/informatievlaanderen/grar-common/compare/v18.1.0...v18.1.1) (2023-02-27)


### Bug Fixes

* bump command handling ([8d05c69](https://github.com/informatievlaanderen/grar-common/commit/8d05c6944ffb760301d0c3d7ab62ed255636f7b9))

# [18.1.0](https://github.com/informatievlaanderen/grar-common/compare/v18.0.0...v18.1.0) (2023-02-22)


### Features

* add StreetNameHomonymAdditionsWereCorrected & StreetNameHomonymAdditionsWereRemoved ([33a45b9](https://github.com/informatievlaanderen/grar-common/commit/33a45b9e606feb354768c66306d7416c17bced73))

# [18.0.0](https://github.com/informatievlaanderen/grar-common/compare/v17.47.0...v18.0.0) (2023-02-21)


### Features

* add AddressWasRejectedBecauseStreetNameWasRejected AddressWasRetiredBecauseStreetNameWasRejected ([b14cfc7](https://github.com/informatievlaanderen/grar-common/commit/b14cfc705ec884dfb7a376c24a2774bcddbbd7d8))
* change isnapshotmanager interface to accept event position ([990f4fb](https://github.com/informatievlaanderen/grar-common/commit/990f4fbad89767d317b5d734385fd18bfcae2e23))


### BREAKING CHANGES

* Add event position as an extra parameter to ISnapshotManager FindMatchingSnapshot
method

# [17.47.0](https://github.com/informatievlaanderen/grar-common/compare/v17.46.0...v17.47.0) (2023-02-01)


### Features

* add provenance.acmidm ([0163267](https://github.com/informatievlaanderen/grar-common/commit/016326712c4cfa451f1f292e549087964086acb9))

# [17.46.0](https://github.com/informatievlaanderen/grar-common/compare/v17.45.1...v17.46.0) (2023-01-12)


### Features

* add BuildingUnitDeregulationWasCorrected ([0c779d9](https://github.com/informatievlaanderen/grar-common/commit/0c779d9f4e1089cf3dee0f2707c1ea1759166b9e))

## [17.45.1](https://github.com/informatievlaanderen/grar-common/compare/v17.45.0...v17.45.1) (2023-01-12)


### Bug Fixes

* rename deregularization to deregulation ([95392cb](https://github.com/informatievlaanderen/grar-common/commit/95392cb4a1d658913ec31a9c387937701c5c14f5))

# [17.45.0](https://github.com/informatievlaanderen/grar-common/compare/v17.44.0...v17.45.0) (2023-01-10)


### Features

* add BuildingUnitRegularizationWasCorrected ([457d11a](https://github.com/informatievlaanderen/grar-common/commit/457d11a4bdee2392439dd8e7af81c8f309a6e6e2))

# [17.44.0](https://github.com/informatievlaanderen/grar-common/compare/v17.43.0...v17.44.0) (2023-01-09)


### Features

* add extension for crabimportmodule registration ([97cd23b](https://github.com/informatievlaanderen/grar-common/commit/97cd23b3b803087163cd5e499639caf371db62bb))

# [17.43.0](https://github.com/informatievlaanderen/grar-common/compare/v17.42.1...v17.43.0) (2023-01-09)


### Features

* add contracts for correct regulate/deregulate address ([72f7f26](https://github.com/informatievlaanderen/grar-common/commit/72f7f26c70f3ea77227965358d8ab367c8903adf))

## [17.42.1](https://github.com/informatievlaanderen/grar-common/compare/v17.42.0...v17.42.1) (2023-01-05)


### Bug Fixes

* dependencies + tests ([697f735](https://github.com/informatievlaanderen/grar-common/commit/697f7358eb307b30a7c272504e489f00dc7d6dda))

# [17.42.0](https://github.com/informatievlaanderen/grar-common/compare/v17.41.6...v17.42.0) (2023-01-03)


### Features

* add remove building events ([02c201b](https://github.com/informatievlaanderen/grar-common/commit/02c201b02380c02e9a2612c8d786fcc3e3776a99))

## [17.41.6](https://github.com/informatievlaanderen/grar-common/compare/v17.41.5...v17.41.6) (2023-01-02)


### Bug Fixes

* Add RoadRegistry to Application enum ([a1546b2](https://github.com/informatievlaanderen/grar-common/commit/a1546b2c7c4761bc246b93ee0fdbfcd3f4b1c76d))
* Add RoadRegistry to Application enum ([3eed866](https://github.com/informatievlaanderen/grar-common/commit/3eed866bf9ce8b0d0a32d2f745b0f1326bf03bf4))

## [17.41.5](https://github.com/informatievlaanderen/grar-common/compare/v17.41.4...v17.41.5) (2022-12-29)


### Bug Fixes

* bump DependencyInjection dependency ([312a0e3](https://github.com/informatievlaanderen/grar-common/commit/312a0e354b951ba7fc689e7584327da1830566ab))

## [17.41.4](https://github.com/informatievlaanderen/grar-common/compare/v17.41.3...v17.41.4) (2022-12-28)


### Bug Fixes

* add Microsoft.Extensions.DependencyInjection ([b449b6d](https://github.com/informatievlaanderen/grar-common/commit/b449b6d3854134ab4bdde9d25e3045a19d512423))

## [17.41.3](https://github.com/informatievlaanderen/grar-common/compare/v17.41.2...v17.41.3) (2022-12-27)


### Bug Fixes

* small fixes ([6c2271a](https://github.com/informatievlaanderen/grar-common/commit/6c2271add33af4ed7557898c3a911f5c4a01489f))

## [17.41.2](https://github.com/informatievlaanderen/grar-common/compare/v17.41.1...v17.41.2) (2022-12-27)


### Bug Fixes

* instant to string ([2fc0d77](https://github.com/informatievlaanderen/grar-common/commit/2fc0d77d0b589cc56b3d2af25fe9084b41a902e6))

## [17.41.1](https://github.com/informatievlaanderen/grar-common/compare/v17.41.0...v17.41.1) (2022-12-27)


### Bug Fixes

* remove legacy from namespace ([dc5e8fb](https://github.com/informatievlaanderen/grar-common/commit/dc5e8fb848a670c8f2e004d02496dc0fedc6b218))

# [17.41.0](https://github.com/informatievlaanderen/grar-common/compare/v17.40.3...v17.41.0) (2022-12-27)


### Features

* add capakey to parcel contracts ([cf7fcab](https://github.com/informatievlaanderen/grar-common/commit/cf7fcab94d1759365fb2f6dfdc118b0982cafd10))

## [17.40.3](https://github.com/informatievlaanderen/grar-common/compare/v17.40.2...v17.40.3) (2022-12-26)


### Bug Fixes

* guid to string ([1706d4d](https://github.com/informatievlaanderen/grar-common/commit/1706d4dad59dba5ff5d73fbb4c8cfbc40b5b91fe))

## [17.40.2](https://github.com/informatievlaanderen/grar-common/compare/v17.40.1...v17.40.2) (2022-12-26)


### Bug Fixes

* guid to string for parcel events ([f44caf0](https://github.com/informatievlaanderen/grar-common/commit/f44caf04a86b797ff00cdb93df9cf293150790c1))

## [17.40.1](https://github.com/informatievlaanderen/grar-common/compare/v17.40.0...v17.40.1) (2022-12-26)


### Bug Fixes

* Guid to string in events ([b10dbf0](https://github.com/informatievlaanderen/grar-common/commit/b10dbf0763876ea2d8ee7e10848a82664f15b8a9))

# [17.40.0](https://github.com/informatievlaanderen/grar-common/compare/v17.39.0...v17.40.0) (2022-12-26)


### Features

* add contract building parcel ([99ce798](https://github.com/informatievlaanderen/grar-common/commit/99ce798b06409764d8158812044a02df3774eec5))
* add parcel & building events ([2512756](https://github.com/informatievlaanderen/grar-common/commit/25127561402b9d32e65bcce5e9436725a9974aaa))

# [17.39.0](https://github.com/informatievlaanderen/grar-common/compare/v17.38.0...v17.39.0) (2022-12-16)


### Features

* bump commandhandling packages ([2eee40a](https://github.com/informatievlaanderen/grar-common/commit/2eee40a3ac13696675effe34665671392133539d))

# [17.38.0](https://github.com/informatievlaanderen/grar-common/compare/v17.37.0...v17.38.0) (2022-12-06)


### Features

* remove gemeente from PositieSpecificatie edit contract ([ff81d76](https://github.com/informatievlaanderen/grar-common/commit/ff81d76c2ae8921cff8071042a69794f713451ae))

# [17.37.0](https://github.com/informatievlaanderen/grar-common/compare/v17.36.0...v17.37.0) (2022-12-02)


### Features

* add gebouweenheid to PositieSpecificatie edit contract ([0a56efa](https://github.com/informatievlaanderen/grar-common/commit/0a56efa526505caf7f709d206b6d4108975d31a5))

# [17.36.0](https://github.com/informatievlaanderen/grar-common/compare/v17.35.3...v17.36.0) (2022-11-23)


### Bug Fixes

* conform to Serializable pattern ([93aeaa0](https://github.com/informatievlaanderen/grar-common/commit/93aeaa0776c012958b830a69b683d277f99b58b5))
* correct fix for unnecessary null check ([739a683](https://github.com/informatievlaanderen/grar-common/commit/739a683e0fbfbdc50a1c04b106e23b9611855633))
* correctly implement Dispose pattern ([8043b92](https://github.com/informatievlaanderen/grar-common/commit/8043b9213b958668ef5bbc0e0278e0a7e2f2ebca))
* don't throw general exceptions ([e9ec48d](https://github.com/informatievlaanderen/grar-common/commit/e9ec48d40bdcbd015bd0633d5faf0f06153e74a5))
* eliminate static ctor ([3415606](https://github.com/informatievlaanderen/grar-common/commit/34156060aa7d20ba443088e050a86c5f379a17f2))
* implement IEqualityComparer ([9069118](https://github.com/informatievlaanderen/grar-common/commit/90691180fc1428d85c4c8bdbea67d7b96002acef))
* make generic params co/contravariant ([dc417c2](https://github.com/informatievlaanderen/grar-common/commit/dc417c227964a3095a0c6531cb70c11b94db5314))
* no public accessibility for fields ([510ea8b](https://github.com/informatievlaanderen/grar-common/commit/510ea8bdd4d68f545812bbd5cef458da43329242))
* replace null check with pattern ([671e619](https://github.com/informatievlaanderen/grar-common/commit/671e619e12d21ccd362fea25b3b1434b471b9036))
* SaveChanges in catch clause must not be cancellable ([d005e0c](https://github.com/informatievlaanderen/grar-common/commit/d005e0c57c247337ffcf0faf767fee40e30a59dc))
* seal private classes ([9bd2a59](https://github.com/informatievlaanderen/grar-common/commit/9bd2a592c840632e216ba10329258af1b0640b18))


### Features

* add postalinformation contracts ([f12af3f](https://github.com/informatievlaanderen/grar-common/commit/f12af3f1a9a2c84e77487f886efd31e8e96050ab))

## [17.35.3](https://github.com/informatievlaanderen/grar-common/compare/v17.35.2...v17.35.3) (2022-11-16)


### Bug Fixes

* remove added GebouweenheidFuncties from legacy ([2642bb7](https://github.com/informatievlaanderen/grar-common/commit/2642bb70a463a14211be047b233eeb10e94743fb))

## [17.35.2](https://github.com/informatievlaanderen/grar-common/compare/v17.35.1...v17.35.2) (2022-11-16)


### Bug Fixes

* type in GebouweenheidFunctie ([0b4be01](https://github.com/informatievlaanderen/grar-common/commit/0b4be01088e6e0c5616fb3658c6543108ae48a56))

## [17.35.1](https://github.com/informatievlaanderen/grar-common/compare/v17.35.0...v17.35.1) (2022-11-16)


### Bug Fixes

* correct gebouweenheidfunctie values according to Oslo values ([a26ae14](https://github.com/informatievlaanderen/grar-common/commit/a26ae14e3e9f3a07c1067a62901e1b830fea4021))

# [17.35.0](https://github.com/informatievlaanderen/grar-common/compare/v17.34.0...v17.35.0) (2022-11-15)


### Features

* add building unit functions ([6e06d4d](https://github.com/informatievlaanderen/grar-common/commit/6e06d4dbee2003dd9c2f702ed269510e3ed28f0b))

# [17.34.0](https://github.com/informatievlaanderen/grar-common/compare/v17.33.2...v17.34.0) (2022-11-09)


### Bug Fixes

* add nuget to dependabot ([9f92873](https://github.com/informatievlaanderen/grar-common/commit/9f92873fd2b1fa4dd6326352db4f9349e69d1910))
* use VBR_SONAR_TOKEN ([0e3ece3](https://github.com/informatievlaanderen/grar-common/commit/0e3ece39505dd026ada348c629217fedd454b83d))


### Features

* catch ArgumentException when validating GML polygon ([af938f5](https://github.com/informatievlaanderen/grar-common/commit/af938f5738bbde3998da0ee4fbf17c7f6f4ed8cf))

## [17.33.2](https://github.com/informatievlaanderen/grar-common/compare/v17.33.1...v17.33.2) (2022-10-21)


### Bug Fixes

* rename SnapshotProducer extension method ([da32b47](https://github.com/informatievlaanderen/grar-common/commit/da32b47a18dd92b89504a0f20bc4b9ba4bd8825f))

## [17.33.1](https://github.com/informatievlaanderen/grar-common/compare/v17.33.0...v17.33.1) (2022-10-21)


### Bug Fixes

* add logging & rename oslo snapshot proxy ([b71c40f](https://github.com/informatievlaanderen/grar-common/commit/b71c40faa642f2f12da8c5374b20b706bf3e217e))

# [17.33.0](https://github.com/informatievlaanderen/grar-common/compare/v17.32.0...v17.33.0) (2022-10-21)


### Features

* add snapshotmanager to oslo ([ff68705](https://github.com/informatievlaanderen/grar-common/commit/ff68705af0222c2003d009cd2a926a6f17cd2285))

# [17.32.0](https://github.com/informatievlaanderen/grar-common/compare/v17.31.0...v17.32.0) (2022-10-11)


### Features

* add StreetNameWasCorrectedFromRejectedToProposed ([f500946](https://github.com/informatievlaanderen/grar-common/commit/f50094640510990205c2c9a3064b2e763ff328b8))

# [17.31.0](https://github.com/informatievlaanderen/grar-common/compare/v17.30.0...v17.31.0) (2022-10-11)


### Features

* StreetNameWasCorrectedFromRetiredToCurrent ([80c57b4](https://github.com/informatievlaanderen/grar-common/commit/80c57b4b70f065fe5b615a8eadde62394c424ee1))

# [17.30.0](https://github.com/informatievlaanderen/grar-common/compare/v17.29.0...v17.30.0) (2022-10-11)


### Features

* add StreetNameWasCorrectedFromApprovedToProposed ([9bf6926](https://github.com/informatievlaanderen/grar-common/commit/9bf692666bc0eb9bc65c362d1042d0f0816e3991))

# [17.29.0](https://github.com/informatievlaanderen/grar-common/compare/v17.28.0...v17.29.0) (2022-10-06)


### Features

* add postinfodetailgemeente ([700535c](https://github.com/informatievlaanderen/grar-common/commit/700535c0c7e6c0bc7c89aa20ae5c16b713e5ce6b))

# [17.28.0](https://github.com/informatievlaanderen/grar-common/compare/v17.27.0...v17.28.0) (2022-10-03)


### Bug Fixes

* correct AddressWasCorrectToProposedV2 to AddressWasCorrectedFromAprovedToProposed ([39fafd8](https://github.com/informatievlaanderen/grar-common/commit/39fafd8a478e6040401a0bb3b283467aeb4c5c5a))


### Features

* Add AddressWasCorrectedFromRetiredToCurrent ([5d46f69](https://github.com/informatievlaanderen/grar-common/commit/5d46f6946f23cfd23bd456e115ba53274ad133ae))

# [17.27.0](https://github.com/informatievlaanderen/grar-common/compare/v17.26.0...v17.27.0) (2022-10-03)


### Features

* add addressRejectionWasCorrected event ([f8a8b2a](https://github.com/informatievlaanderen/grar-common/commit/f8a8b2a56c6a9e4e67a122aa2c34cdc3d7380b1a))

# [17.26.0](https://github.com/informatievlaanderen/grar-common/compare/v17.25.0...v17.26.0) (2022-09-29)


### Features

* add AddressWasCorrectedToProposedV2 ([607e675](https://github.com/informatievlaanderen/grar-common/commit/607e675b8905cc8b491fc677e3dfeffbc722e654))
* add AddressWasCorrectedToProposedV2 ([a32702e](https://github.com/informatievlaanderen/grar-common/commit/a32702e0edb9d3227d8a637e4240625fa696cdd8))

# [17.25.0](https://github.com/informatievlaanderen/grar-common/compare/v17.24.1...v17.25.0) (2022-09-28)


### Features

* add addressBoxNumberWasCorrectedV2 ([415760c](https://github.com/informatievlaanderen/grar-common/commit/415760c598e026f163f0979871db13ac4aea25f2))

## [17.24.1](https://github.com/informatievlaanderen/grar-common/compare/v17.24.0...v17.24.1) (2022-09-15)


### Bug Fixes

* include address box number ids in event when postal code is changed ([7977682](https://github.com/informatievlaanderen/grar-common/commit/79776820241bf9c79bdbbaf581c209e8c449863c))

# [17.24.0](https://github.com/informatievlaanderen/grar-common/compare/v17.23.0...v17.24.0) (2022-09-15)


### Features

* AddressHouseNumberWasCorrectedV2 ([6385704](https://github.com/informatievlaanderen/grar-common/commit/6385704dbf84d646e3e7d6f606670af694eb9709))

# [17.23.0](https://github.com/informatievlaanderen/grar-common/compare/v17.22.0...v17.23.0) (2022-09-14)


### Features

* AddressPostalCodeWasCorrectedV2 ([b95b8df](https://github.com/informatievlaanderen/grar-common/commit/b95b8df7467637033effba2b7f7e975bf9cd1a6e))

# [17.22.0](https://github.com/informatievlaanderen/grar-common/compare/v17.21.0...v17.22.0) (2022-09-13)


### Features

* AddressPostalCodeWasChangedV2 ([f81d5e8](https://github.com/informatievlaanderen/grar-common/commit/f81d5e852da41171fd76bb0e5a9cd477f4d845e1))

# [17.21.0](https://github.com/informatievlaanderen/grar-common/compare/v17.20.1...v17.21.0) (2022-09-12)


### Features

* add AddressWasRemovedV2 ([cdef5ae](https://github.com/informatievlaanderen/grar-common/commit/cdef5ae4a8a748590e6ae6ca8e9d0de2fcb3455b))

## [17.20.1](https://github.com/informatievlaanderen/grar-common/compare/v17.20.0...v17.20.1) (2022-08-31)


### Bug Fixes

* docs PositieSpecificatie ([e079b5f](https://github.com/informatievlaanderen/grar-common/commit/e079b5fad0faf5a5d5b6dee5d5e8a46f712a84da))

# [17.20.0](https://github.com/informatievlaanderen/grar-common/compare/v17.19.0...v17.20.0) (2022-08-29)


### Features

* add NetTopology Geometry extension CentroidWithinArea ([15f9a32](https://github.com/informatievlaanderen/grar-common/commit/15f9a329c3e3eb883a2537a3debb2e49686b84b1))

# [17.19.0](https://github.com/informatievlaanderen/grar-common/compare/v17.18.0...v17.19.0) (2022-08-26)


### Features

* bump packages ([c959e6a](https://github.com/informatievlaanderen/grar-common/commit/c959e6a5dbad4535f7a4c13f45cc7f01b8b17b80))

# [17.18.0](https://github.com/informatievlaanderen/grar-common/compare/v17.17.0...v17.18.0) (2022-08-24)


### Features

* extend AddressWasProposedV2 with geometry ([b8852b6](https://github.com/informatievlaanderen/grar-common/commit/b8852b6c28d584907d41bda921b48bf1f7f7cfc5))

# [17.17.0](https://github.com/informatievlaanderen/grar-common/compare/v17.16.0...v17.17.0) (2022-08-23)


### Features

* add streetname status Rejected ([cca6791](https://github.com/informatievlaanderen/grar-common/commit/cca6791d40c87e8bcc0381f4e256c49fefb1377f))

# [17.16.0](https://github.com/informatievlaanderen/grar-common/compare/v17.15.2...v17.16.0) (2022-08-22)


### Features

* add addressPositionWasCorrectedV2 ([1e98771](https://github.com/informatievlaanderen/grar-common/commit/1e9877171c9bf9c35d16e8141b7748a9c0e902de))

## [17.15.2](https://github.com/informatievlaanderen/grar-common/compare/v17.15.1...v17.15.2) (2022-08-22)


### Bug Fixes

* remove `wegsegment` from PositieSpecificatie enum ([f6e8aaa](https://github.com/informatievlaanderen/grar-common/commit/f6e8aaa457f679d54aac001fb5c3453d1406a7c0))

## [17.15.1](https://github.com/informatievlaanderen/grar-common/compare/v17.15.0...v17.15.1) (2022-08-19)


### Bug Fixes

* style to trigger build ([69174a6](https://github.com/informatievlaanderen/grar-common/commit/69174a6bf269f237523d5cbf92d6e6e236575e91))

# [17.15.0](https://github.com/informatievlaanderen/grar-common/compare/v17.14.0...v17.15.0) (2022-08-19)


### Features

* add AddressPositionWasChanged ([007ce05](https://github.com/informatievlaanderen/grar-common/commit/007ce0546a5fd2f472eba48c7cc3bc6d458d5365))

# [17.14.0](https://github.com/informatievlaanderen/grar-common/compare/v17.13.0...v17.14.0) (2022-08-17)


### Features

* add PositieSpecificatieMethode ([112b408](https://github.com/informatievlaanderen/grar-common/commit/112b4085c0165c391792dfc1aa177d2ed60ca97c))

# [17.13.0](https://github.com/informatievlaanderen/grar-common/compare/v17.12.2...v17.13.0) (2022-08-12)


### Features

* add AddressWasRejectedBecauseHouseNumberWasRetired ([798cfc0](https://github.com/informatievlaanderen/grar-common/commit/798cfc0313b8f13980f5e66b2d9bebf0e7ca76f5))

## [17.12.2](https://github.com/informatievlaanderen/grar-common/compare/v17.12.1...v17.12.2) (2022-08-12)


### Bug Fixes

* style to trigger build ([1c84407](https://github.com/informatievlaanderen/grar-common/commit/1c8440730002cab841a5aaf20647015d7ae6b994))

## [17.12.1](https://github.com/informatievlaanderen/grar-common/compare/v17.12.0...v17.12.1) (2022-08-11)


### Bug Fixes

* rename StreetNameNameWasCorrectedV2 to StreetNameNamesWereCorrected ([0c39c88](https://github.com/informatievlaanderen/grar-common/commit/0c39c88674de062a63d0a6cae7c8d0e9177c2bef))

# [17.12.0](https://github.com/informatievlaanderen/grar-common/compare/v17.11.0...v17.12.0) (2022-08-10)


### Features

* Add address legacy status 'afgekeurd' ([fbc2652](https://github.com/informatievlaanderen/grar-common/commit/fbc2652d6863026c73871651b4341f3b7776c7d5))

# [17.11.0](https://github.com/informatievlaanderen/grar-common/compare/v17.10.0...v17.11.0) (2022-08-09)


### Features

* add StreetNameNameWasCorrectedV2 ([b6db97d](https://github.com/informatievlaanderen/grar-common/commit/b6db97d6f9f5155d35146874f9cd5e9506bb3809))

# [17.10.0](https://github.com/informatievlaanderen/grar-common/compare/v17.9.0...v17.10.0) (2022-08-08)


### Features

* Add StreetNameWasRetired to AddressRegistry contracts ([158a865](https://github.com/informatievlaanderen/grar-common/commit/158a86578df4013e63430570cbe423f6160ba3a7))

# [17.9.0](https://github.com/informatievlaanderen/grar-common/compare/v17.8.0...v17.9.0) (2022-08-08)


### Features

* trigger version build ([5a5c5da](https://github.com/informatievlaanderen/grar-common/commit/5a5c5da642c95451967135f18f65ba8fed6587e7))

# [17.8.0](https://github.com/informatievlaanderen/grar-common/compare/v17.7.2...v17.8.0) (2022-08-05)


### Features

* add StreetNameWasRejected ([c174958](https://github.com/informatievlaanderen/grar-common/commit/c1749584a39b0c46566563464a70db5dfd896fd5))

## [17.7.2](https://github.com/informatievlaanderen/grar-common/compare/v17.7.1...v17.7.2) (2022-08-02)


### Bug Fixes

* version bump after adding additional retire and reject address events ([4b0caf6](https://github.com/informatievlaanderen/grar-common/commit/4b0caf6e3ac5fd94863f489860ed44b333a5d5ca))

## [17.7.1](https://github.com/informatievlaanderen/grar-common/compare/v17.7.0...v17.7.1) (2022-08-01)


### Bug Fixes

* naming AddressWasRegularized ([2d53414](https://github.com/informatievlaanderen/grar-common/commit/2d534143d4e8a702a643582387b9317e37de4951))

# [17.7.0](https://github.com/informatievlaanderen/grar-common/compare/v17.6.0...v17.7.0) (2022-08-01)


### Features

* add address was regulated ([e064ae3](https://github.com/informatievlaanderen/grar-common/commit/e064ae3ee89e6a582cda1a904c12f575f0fbed8c))

# [17.6.0](https://github.com/informatievlaanderen/grar-common/compare/v17.5.0...v17.6.0) (2022-07-29)


### Features

* add AddressWasDeregulated ([13eb8d2](https://github.com/informatievlaanderen/grar-common/commit/13eb8d245824b1ea990f55f0ca793c116b730c87))

# [17.5.0](https://github.com/informatievlaanderen/grar-common/compare/v17.4.2...v17.5.0) (2022-07-28)


### Features

* add event AddressWasRejected ([3f15733](https://github.com/informatievlaanderen/grar-common/commit/3f15733840f19d85d649ff1c5ae3654a2387e7d4))

## [17.4.2](https://github.com/informatievlaanderen/grar-common/compare/v17.4.1...v17.4.2) (2022-07-27)


### Bug Fixes

* bump dependencies ([3466017](https://github.com/informatievlaanderen/grar-common/commit/34660173ed6a9824cbc682b1d0b38cd3013f3e0e))

## [17.4.1](https://github.com/informatievlaanderen/grar-common/compare/v17.4.0...v17.4.1) (2022-07-01)


### Bug Fixes

* correct namespace of PositieGeometrieMethode ([3654265](https://github.com/informatievlaanderen/grar-common/commit/365426528242d76c0e535793f8dde433c2ab5348))

# [17.4.0](https://github.com/informatievlaanderen/grar-common/compare/v17.3.1...v17.4.0) (2022-06-30)


### Bug Fixes

* build ([b444540](https://github.com/informatievlaanderen/grar-common/commit/b444540e2766598904a0da6d798932b057bb3f93))


### Features

* add edit project ([02f1295](https://github.com/informatievlaanderen/grar-common/commit/02f1295db28a6fe9cc808bba372fe73762fe5bb4))

## [17.3.1](https://github.com/informatievlaanderen/grar-common/compare/v17.3.0...v17.3.1) (2022-05-27)


### Bug Fixes

* missing constructor in address contract ([51adc3e](https://github.com/informatievlaanderen/grar-common/commit/51adc3eda4eb6ff48fc05ebffc9e13c86cc46621))
* version bump ([0f2732e](https://github.com/informatievlaanderen/grar-common/commit/0f2732ea3467209b0c7bfd4e1b2797bd946ae8ef))

## [17.3.1](https://github.com/informatievlaanderen/grar-common/compare/v17.3.0...v17.3.1) (2022-05-27)


### Bug Fixes

* missing constructor in address contract ([51adc3e](https://github.com/informatievlaanderen/grar-common/commit/51adc3eda4eb6ff48fc05ebffc9e13c86cc46621))

# [17.3.0](https://github.com/informatievlaanderen/grar-common/compare/v17.2.2...v17.3.0) (2022-05-24)


### Features

* add addressregistry contracts ([030e1cf](https://github.com/informatievlaanderen/grar-common/commit/030e1cf974bcf28c491d44948cedb3064c7644e7))

## [17.2.2](https://github.com/informatievlaanderen/grar-common/compare/v17.2.1...v17.2.2) (2022-04-29)


### Bug Fixes

* run sonar end when release version != none ([fd24ceb](https://github.com/informatievlaanderen/grar-common/commit/fd24ceb7bb191780d4bb28999f5530504d07219f))

## [17.2.1](https://github.com/informatievlaanderen/grar-common/compare/v17.2.0...v17.2.1) (2022-04-27)


### Bug Fixes

* redirect sonar to /dev/null ([2430b43](https://github.com/informatievlaanderen/grar-common/commit/2430b43adcac5e5a2cbaf6db96a3389cbbcd7aed))

# [17.2.0](https://github.com/informatievlaanderen/grar-common/compare/v17.1.0...v17.2.0) (2022-04-03)


### Features

* add AddEventHash pipe ([2af5640](https://github.com/informatievlaanderen/grar-common/commit/2af5640aa9854b72aed457c5f97d4ab82dd51d06))

# [17.1.0](https://github.com/informatievlaanderen/grar-common/compare/v17.0.0...v17.1.0) (2022-04-01)


### Features

* add extension method to calculate eventhash ([c264ee8](https://github.com/informatievlaanderen/grar-common/commit/c264ee8d7d8867a622d0ec502d313d18569a7785))

# [17.0.0](https://github.com/informatievlaanderen/grar-common/compare/v16.16.3...v17.0.0) (2022-03-28)


### Features

* move to dotnet 6.0.3 ([2385743](https://github.com/informatievlaanderen/grar-common/commit/2385743e59ddf726a13b85234a91436c482d9b10))


### BREAKING CHANGES

* move to dotnet 6.0.3

## [16.16.3](https://github.com/informatievlaanderen/grar-common/compare/v16.16.2...v16.16.3) (2022-03-21)


### Bug Fixes

* add 3 new streetname events ([8fee5e0](https://github.com/informatievlaanderen/grar-common/commit/8fee5e0843f7286d1e6a001f1d81c843756e2f74))

## [16.16.2](https://github.com/informatievlaanderen/grar-common/compare/v16.16.1...v16.16.2) (2022-03-21)


### Bug Fixes

* municipalityid to string type in streetname events ([3a9d772](https://github.com/informatievlaanderen/grar-common/commit/3a9d772154717fb707739451d40ce4433d256295))

## [16.16.1](https://github.com/informatievlaanderen/grar-common/compare/v16.16.0...v16.16.1) (2022-03-21)


### Bug Fixes

* guid to string in streetname events ([f0f008e](https://github.com/informatievlaanderen/grar-common/commit/f0f008e8958df6603933386ea6e4850035b9b40b))

# [16.16.0](https://github.com/informatievlaanderen/grar-common/compare/v16.15.1...v16.16.0) (2022-03-21)


### Features

* add streetname events ([8114453](https://github.com/informatievlaanderen/grar-common/commit/8114453686f5a8827b1249ee6f68590205c1798f))

## [16.15.1](https://github.com/informatievlaanderen/grar-common/compare/v16.15.0...v16.15.1) (2022-03-11)


### Bug Fixes

* add timestamp to Reflect in Provenance.Provenance ([4f4c587](https://github.com/informatievlaanderen/grar-common/commit/4f4c587e21d8cd5339d667371abc552f83565829))

# [16.15.0](https://github.com/informatievlaanderen/grar-common/compare/v16.14.1...v16.15.0) (2022-03-09)


### Features

* add identity fields to provenance ([0d2eae1](https://github.com/informatievlaanderen/grar-common/commit/0d2eae14f81369aa1d655ccb9ffc1a1969c506a9))

## [16.14.1](https://github.com/informatievlaanderen/grar-common/compare/v16.14.0...v16.14.1) (2022-03-01)


### Reverts

* Revert "feat: change GetHash method to Hash property" ([6d50f06](https://github.com/informatievlaanderen/grar-common/commit/6d50f06e7d531f30531c04917051ee557f73cc81))

# [16.14.0](https://github.com/informatievlaanderen/grar-common/compare/v16.13.0...v16.14.0) (2022-03-01)


### Features

* change GetHash method to Hash property ([e41f6b1](https://github.com/informatievlaanderen/grar-common/commit/e41f6b1b905e4d6b466377de345106bbade676c5))

# [16.13.0](https://github.com/informatievlaanderen/grar-common/compare/v16.12.0...v16.13.0) (2022-02-28)


### Features

* add IHaveHash & IHaveHashFields ([27040d8](https://github.com/informatievlaanderen/grar-common/commit/27040d840461fc843de587616917616d9a5e8d79))

# [16.12.0](https://github.com/informatievlaanderen/grar-common/compare/v16.11.6...v16.12.0) (2022-02-22)


### Features

* add IHasCommandProvenance ([cf38d12](https://github.com/informatievlaanderen/grar-common/commit/cf38d121b858a2a9054386fd55516fde1b24bf3a))

## [16.11.6](https://github.com/informatievlaanderen/grar-common/compare/v16.11.5...v16.11.6) (2022-02-03)


### Bug Fixes

* remove operator from provenance contract ([4ed97f5](https://github.com/informatievlaanderen/grar-common/commit/4ed97f576659ae213d412809fe2d82372f3c4cc0))

## [16.11.5](https://github.com/informatievlaanderen/grar-common/compare/v16.11.4...v16.11.5) (2022-01-31)


### Bug Fixes

* correct name of municipality facility contract ([9d5cd71](https://github.com/informatievlaanderen/grar-common/commit/9d5cd7188d5581d751fd1b9b563fbe1c1c653ae7))

## [16.11.4](https://github.com/informatievlaanderen/grar-common/compare/v16.11.3...v16.11.4) (2022-01-25)


### Bug Fixes

* add Provenance ctor ([f16e04e](https://github.com/informatievlaanderen/grar-common/commit/f16e04e1d5cc5c2f0bc9d72f15680589abad1836))

## [16.11.3](https://github.com/informatievlaanderen/grar-common/compare/v16.11.2...v16.11.3) (2022-01-18)


### Bug Fixes

* change docs GML polygon ([feedc00](https://github.com/informatievlaanderen/grar-common/commit/feedc005ab2b695ab8c82091c50eb619ade7065f))

## [16.11.2](https://github.com/informatievlaanderen/grar-common/compare/v16.11.1...v16.11.2) (2021-12-21)


### Bug Fixes

* gawr-2513 api docs ([4d884fd](https://github.com/informatievlaanderen/grar-common/commit/4d884fdaf541aab1dc2b2d1eada870ff6cf3827d))

## [16.11.1](https://github.com/informatievlaanderen/grar-common/compare/v16.11.0...v16.11.1) (2021-12-13)


### Bug Fixes

* add GmlJsonPolygon ([8c7b54d](https://github.com/informatievlaanderen/grar-common/commit/8c7b54d1822c53929e1fc1540a22cb38282c507d))

# [16.11.0](https://github.com/informatievlaanderen/grar-common/compare/v16.10.0...v16.11.0) (2021-12-13)


### Features

* add GmlJsonGeometry with Point child ([332681c](https://github.com/informatievlaanderen/grar-common/commit/332681c1525fac526a8ba3ad61bf275ca5f7232c))

# [16.10.0](https://github.com/informatievlaanderen/grar-common/compare/v16.9.1...v16.10.0) (2021-11-17)


### Features

* add crab events ([a9d5daa](https://github.com/informatievlaanderen/grar-common/commit/a9d5daafb7b3cdd9858491aad800adf6e36c50d5))

## [16.9.1](https://github.com/informatievlaanderen/grar-common/compare/v16.9.0...v16.9.1) (2021-11-16)


### Bug Fixes

* add marker interface ([3b412a7](https://github.com/informatievlaanderen/grar-common/commit/3b412a7caebf68466a4948763a588fbaea5025ed))

# [16.9.0](https://github.com/informatievlaanderen/grar-common/compare/v16.8.3...v16.9.0) (2021-11-16)


### Features

* add Contracts ([58d7d44](https://github.com/informatievlaanderen/grar-common/commit/58d7d44c38d568689325a5962751da8b28709895))
* making contracts WIP ([72506d6](https://github.com/informatievlaanderen/grar-common/commit/72506d6c479b64fe1e963000666c9b39a9371f9b))

## [16.8.3](https://github.com/informatievlaanderen/grar-common/compare/v16.8.2...v16.8.3) (2021-11-02)


### Bug Fixes

* gawr 2022 corrected building unit docu ([3764981](https://github.com/informatievlaanderen/grar-common/commit/37649819a23a787aada3d9ff37180c014c25c9c5))

## [16.8.2](https://github.com/informatievlaanderen/grar-common/compare/v16.8.1...v16.8.2) (2021-10-22)


### Bug Fixes

* gawr-2202 changed swashbuckle docs ([f78868f](https://github.com/informatievlaanderen/grar-common/commit/f78868f0c6575eb1b43adbed79807a6cd64c285d))

## [16.8.1](https://github.com/informatievlaanderen/grar-common/compare/v16.8.0...v16.8.1) (2021-10-19)


### Bug Fixes

* gawr-2202 changed swashbuckle docs ([f0e5b60](https://github.com/informatievlaanderen/grar-common/commit/f0e5b601a15a0279075e53eeb0a0bb56fe6ee430))

# [16.8.0](https://github.com/informatievlaanderen/grar-common/compare/v16.7.2...v16.8.0) (2021-10-04)


### Features

* adding extension method to configure offset for api examples ([df0aae9](https://github.com/informatievlaanderen/grar-common/commit/df0aae986fa98b8d9023ee7343c18a53687aee4f))

## [16.7.2](https://github.com/informatievlaanderen/grar-common/compare/v16.7.1...v16.7.2) (2021-09-29)


### Bug Fixes

* gawr-623 api documentation ([88513b2](https://github.com/informatievlaanderen/grar-common/commit/88513b2131adc01bf971144c9218afb1a32cbda9))

## [16.7.1](https://github.com/informatievlaanderen/grar-common/compare/v16.7.0...v16.7.1) (2021-08-26)


### Bug Fixes

* change name of metadata field to dutch GRAR-2060 ([03abb47](https://github.com/informatievlaanderen/grar-common/commit/03abb4773819ce32701bd54236a1df3bab434fa0))

# [16.7.0](https://github.com/informatievlaanderen/grar-common/compare/v16.6.3...v16.7.0) (2021-08-24)


### Features

* add MetadataDbFile feature to ExtractBuilder ([c740910](https://github.com/informatievlaanderen/grar-common/commit/c7409104bb937ba95c917bd9a0d47b4ac0273280))

## [16.6.3](https://github.com/informatievlaanderen/grar-common/compare/v16.6.2...v16.6.3) (2021-06-17)


### Bug Fixes

* update nuget package ([712d29b](https://github.com/informatievlaanderen/grar-common/commit/712d29ba9a1b596a56aecf049917bb9d305026d1))

## [16.6.2](https://github.com/informatievlaanderen/grar-common/compare/v16.6.1...v16.6.2) (2021-05-31)


### Bug Fixes

* bump api ([01f7f31](https://github.com/informatievlaanderen/grar-common/commit/01f7f31a913f3a565b720fe61790a29b3dc0967f))

## [16.6.1](https://github.com/informatievlaanderen/grar-common/compare/v16.6.0...v16.6.1) (2021-05-28)


### Bug Fixes

* move to 5.0.6 ([17530d0](https://github.com/informatievlaanderen/grar-common/commit/17530d0d044e3d641ca48fbe13e9e22e2445197f))

# [16.6.0](https://github.com/informatievlaanderen/grar-common/compare/v16.5.1...v16.6.0) (2021-05-03)


### Features

* add Digitaal Vlaanderen to provenance ([866cd66](https://github.com/informatievlaanderen/grar-common/commit/866cd6612eaced87fead1884dde0842eed59ad18))

## [16.5.1](https://github.com/informatievlaanderen/grar-common/compare/v16.5.0...v16.5.1) (2021-04-23)


### Bug Fixes

* bump command-handling packages ([83ccd88](https://github.com/informatievlaanderen/grar-common/commit/83ccd88fa0845bc3f5e90c700dd94b0c0f1b435c))

# [16.5.0](https://github.com/informatievlaanderen/grar-common/compare/v16.4.3...v16.5.0) (2021-04-22)


### Features

* add snapshotting to IdempotencyCommandHandler ([f0d15b5](https://github.com/informatievlaanderen/grar-common/commit/f0d15b5c2ff5aac65c71e3433494ef5192829550))

## [16.4.3](https://github.com/informatievlaanderen/grar-common/compare/v16.4.2...v16.4.3) (2021-03-22)


### Bug Fixes

* remove ridingwolf, collaboration ended ([f7b1119](https://github.com/informatievlaanderen/grar-common/commit/f7b1119c67ebee02d4d66fa8124c99922b363bed))

## [16.4.2](https://github.com/informatievlaanderen/grar-common/compare/v16.4.1...v16.4.2) (2021-02-02)


### Bug Fixes

* move to 5.0.2 ([c9c13ef](https://github.com/informatievlaanderen/grar-common/commit/c9c13efa7265b4b2bfdcf93923ccdb540e91877c))

## [16.4.1](https://github.com/informatievlaanderen/grar-common/compare/v16.4.0...v16.4.1) (2020-12-21)


### Bug Fixes

* move to 5.0.1 ([b742ddc](https://github.com/informatievlaanderen/grar-common/commit/b742ddc5a93f8e12ea271d9676ece88bee04b110))

# [16.4.0](https://github.com/informatievlaanderen/grar-common/compare/v16.3.2...v16.4.0) (2020-11-27)


### Bug Fixes

* add Oslo nuget package ([08fa311](https://github.com/informatievlaanderen/grar-common/commit/08fa311e06c4ce784bf383a19563ca20a8656e1a))
* write file templates ([ed9b4ea](https://github.com/informatievlaanderen/grar-common/commit/ed9b4ea66b18d74fb837d7ed0e220477bc40501e))
* xs modifier ([45383b0](https://github.com/informatievlaanderen/grar-common/commit/45383b07516e584aad52091c468c5b8179864bee))


### Features

* fetch jsonld context from source ([e425ea9](https://github.com/informatievlaanderen/grar-common/commit/e425ea92d22f9d9adc426e7f9c7efdddbb063026))
* generate context property code files ([d8666e8](https://github.com/informatievlaanderen/grar-common/commit/d8666e844da7ab2a16625473ac6c41f2035144fe))

## [16.3.2](https://github.com/informatievlaanderen/grar-common/compare/v16.3.1...v16.3.2) (2020-11-19)


### Bug Fixes

* update eventhandling reference ([3a9c6bd](https://github.com/informatievlaanderen/grar-common/commit/3a9c6bda39db7533975eedd92386f73793f7b45d))

## [16.3.1](https://github.com/informatievlaanderen/grar-common/compare/v16.3.0...v16.3.1) (2020-11-18)


### Bug Fixes

* remove set-env usage in gh-actions ([ad45143](https://github.com/informatievlaanderen/grar-common/commit/ad45143785a5468b147ad2a071511d44b95336e9))

# [16.3.0](https://github.com/informatievlaanderen/grar-common/compare/v16.2.0...v16.3.0) (2020-09-21)


### Bug Fixes

* move to 3.1.8 ([fb3f28c](https://github.com/informatievlaanderen/grar-common/commit/fb3f28ca0f60340d716e4873f5e58a5ade635db7))


### Features

* get all statuses for all import feeds GRAR-1400 ([ce3b1a1](https://github.com/informatievlaanderen/grar-common/commit/ce3b1a1bb218d19a79248a85b4fc8068529c9e78))
* get the current import status GRAR-1400 ([950359b](https://github.com/informatievlaanderen/grar-common/commit/950359bfc39fe749e020b7191c2415b99f3549f3))

# [16.2.0](https://github.com/informatievlaanderen/grar-common/compare/v16.1.2...v16.2.0) (2020-09-09)


### Features

* add registers as application provenance ([daee546](https://github.com/informatievlaanderen/grar-common/commit/daee546b479ded5875323a93a2fe7322c52b3c51))

## [16.1.2](https://github.com/informatievlaanderen/grar-common/compare/v16.1.1...v16.1.2) (2020-09-04)


### Bug Fixes

* empty operator now maps to default reason GRAR-1535 ([28b1587](https://github.com/informatievlaanderen/grar-common/commit/28b1587fb9fe3c64e99fd6397b666b44a618549a))

## [16.1.1](https://github.com/informatievlaanderen/grar-common/compare/v16.1.0...v16.1.1) (2020-09-02)


### Bug Fixes

* style to force build ([811d158](https://github.com/informatievlaanderen/grar-common/commit/811d1589fea66d20013b230cb163c8bfa8c1e142))

# [16.1.0](https://github.com/informatievlaanderen/grar-common/compare/v16.0.1...v16.1.0) (2020-08-10)


### Features

* add uri based oslo identifier ([e2659c0](https://github.com/informatievlaanderen/grar-common/commit/e2659c06814c14a26941e1b50a7b5d6844174c66))

## [16.0.1](https://github.com/informatievlaanderen/grar-common/compare/v16.0.0...v16.0.1) (2020-07-18)


### Bug Fixes

* move to 3.1.6 ([89f675b](https://github.com/informatievlaanderen/grar-common/commit/89f675b299d902ed27e2d52d7bf94213ece34e1f))

# [16.0.0](https://github.com/informatievlaanderen/grar-common/compare/v15.6.4...v16.0.0) (2020-07-14)


### Features

* add timestamp to syndication provenance GRAR-1451 ([034d995](https://github.com/informatievlaanderen/grar-common/commit/034d995fb2618a577f051e748afc51f2be6a6e0a))


### BREAKING CHANGES

* Add timestamp (Instant or DateTimeOffset) to ctor of provenance syndication

## [15.6.4](https://github.com/informatievlaanderen/grar-common/compare/v15.6.3...v15.6.4) (2020-07-02)

## [15.6.3](https://github.com/informatievlaanderen/grar-common/compare/v15.6.2...v15.6.3) (2020-07-02)


### Bug Fixes

* update streamstore ([9a403cc](https://github.com/informatievlaanderen/grar-common/commit/9a403ccdf9bef1137fb89c60c01317b57eb0f8d8))

## [15.6.2](https://github.com/informatievlaanderen/grar-common/compare/v15.6.1...v15.6.2) (2020-06-19)


### Bug Fixes

* move to 3.1.5 ([8cf910f](https://github.com/informatievlaanderen/grar-common/commit/8cf910f7788227c3f8f7c59e53bda377aaa98cf3))

## [15.6.1](https://github.com/informatievlaanderen/grar-common/compare/v15.6.0...v15.6.1) (2020-06-10)


### Bug Fixes

* correct typo GRAR-1330 ([66827e6](https://github.com/informatievlaanderen/grar-common/commit/66827e67779bde5eb0217b853187d09f1eabf930))
* remove whitespace characters in prj files GRAR-1330 ([8b3cc2d](https://github.com/informatievlaanderen/grar-common/commit/8b3cc2d8cd40516798b6a2bcfca289025bebe137))

# [15.6.0](https://github.com/informatievlaanderen/grar-common/compare/v15.5.3...v15.6.0) (2020-05-22)


### Features

* add prj files to extract GRAR-356 ([112b262](https://github.com/informatievlaanderen/grar-common/commit/112b262bf530b7d284bea4ae1448d803c19edb86))

## [15.5.3](https://github.com/informatievlaanderen/grar-common/compare/v15.5.2...v15.5.3) (2020-05-18)


### Bug Fixes

* move to 3.1.4 ([960b82c](https://github.com/informatievlaanderen/grar-common/commit/960b82c3b6d32477d52fc83dce337bd440f31e6c))
* move to GH-actions ([d6f1886](https://github.com/informatievlaanderen/grar-common/commit/d6f188616ee149cf0ee9710aa44166083558d7aa))

## [15.5.2](https://github.com/informatievlaanderen/grar-common/compare/v15.5.1...v15.5.2) (2020-04-28)


### Bug Fixes

* add documentation for GeoJson objects GRAR-412 ([34b7ca1](https://github.com/informatievlaanderen/grar-common/commit/34b7ca1))

## [15.5.1](https://github.com/informatievlaanderen/grar-common/compare/v15.5.0...v15.5.1) (2020-04-28)


### Bug Fixes

* compare DateTimeOffset types correctly for SetCurrent batch ([cb3782e](https://github.com/informatievlaanderen/grar-common/commit/cb3782e))

# [15.5.0](https://github.com/informatievlaanderen/grar-common/compare/v15.4.4...v15.5.0) (2020-04-14)


### Features

* split getting options and initialize import in IApiProxy GRAR-1188 ([913fcea](https://github.com/informatievlaanderen/grar-common/commit/913fcea))

## [15.4.4](https://github.com/informatievlaanderen/grar-common/compare/v15.4.3...v15.4.4) (2020-04-10)


### Bug Fixes

* find import status by from & feedname ([3ac3a8b](https://github.com/informatievlaanderen/grar-common/commit/3ac3a8b))

## [15.4.3](https://github.com/informatievlaanderen/grar-common/compare/v15.4.2...v15.4.3) (2020-04-10)


### Bug Fixes

* correct schema for import status migration ([4e72408](https://github.com/informatievlaanderen/grar-common/commit/4e72408))

## [15.4.2](https://github.com/informatievlaanderen/grar-common/compare/v15.4.1...v15.4.2) (2020-04-09)


### Bug Fixes

* dont run importer between certain hours ([c3318d8](https://github.com/informatievlaanderen/grar-common/commit/c3318d8))

## [15.4.1](https://github.com/informatievlaanderen/grar-common/compare/v15.4.0...v15.4.1) (2020-04-08)


### Bug Fixes

* add migrations for importstatus table ([a0d87d4](https://github.com/informatievlaanderen/grar-common/commit/a0d87d4))
* use DateTimeOffset and Instant to determine crab scope ([a08aa14](https://github.com/informatievlaanderen/grar-common/commit/a08aa14))

# [15.4.0](https://github.com/informatievlaanderen/grar-common/compare/v15.3.0...v15.4.0) (2020-03-21)


### Features

* add specific identificators overloads ([8fe977c](https://github.com/informatievlaanderen/grar-common/commit/8fe977c))

# [15.3.0](https://github.com/informatievlaanderen/grar-common/compare/v15.2.3...v15.3.0) (2020-03-21)


### Features

* add overload identificator legacy ([1388b7b](https://github.com/informatievlaanderen/grar-common/commit/1388b7b))

## [15.2.3](https://github.com/informatievlaanderen/grar-common/compare/v15.2.2...v15.2.3) (2020-03-20)


### Bug Fixes

* versie is represented as string for Identificator ([deed512](https://github.com/informatievlaanderen/grar-common/commit/deed512))

## [15.2.2](https://github.com/informatievlaanderen/grar-common/compare/v15.2.1...v15.2.2) (2020-03-20)


### Bug Fixes

* build package include Serilog.Sinks.Email ref ([be5d92c](https://github.com/informatievlaanderen/grar-common/commit/be5d92c))

## [15.2.1](https://github.com/informatievlaanderen/grar-common/compare/v15.2.0...v15.2.1) (2020-03-19)


### Bug Fixes

* use correct build user ([ec750d9](https://github.com/informatievlaanderen/grar-common/commit/ec750d9))

# [15.2.0](https://github.com/informatievlaanderen/grar-common/compare/v15.1.0...v15.2.0) (2020-03-19)


### Features

* add extension method to send mails in importer ([ca6aba9](https://github.com/informatievlaanderen/grar-common/commit/ca6aba9))

# [15.1.0](https://github.com/informatievlaanderen/grar-common/compare/v15.0.6...v15.1.0) (2020-03-06)


### Features

* add TotaalAantal response ([eec025b](https://github.com/informatievlaanderen/grar-common/commit/eec025b))

## [15.0.6](https://github.com/informatievlaanderen/grar-common/compare/v15.0.5...v15.0.6) (2020-03-05)


### Bug Fixes

* 'AddProvenance' no longer crashes is no changes are detected ([fdb1ae2](https://github.com/informatievlaanderen/grar-common/commit/fdb1ae2))

## [15.0.5](https://github.com/informatievlaanderen/grar-common/compare/v15.0.4...v15.0.5) (2020-03-03)


### Bug Fixes

* force build ([490b80b](https://github.com/informatievlaanderen/grar-common/commit/490b80b))

## [15.0.4](https://github.com/informatievlaanderen/grar-common/compare/v15.0.3...v15.0.4) (2020-03-03)


### Bug Fixes

* bump netcore to 3.1.2 ([240bac0](https://github.com/informatievlaanderen/grar-common/commit/240bac0))

## [15.0.3](https://github.com/informatievlaanderen/grar-common/compare/v15.0.2...v15.0.3) (2020-02-26)


### Bug Fixes

* udate basisregisters api dependency ([230266a](https://github.com/informatievlaanderen/grar-common/commit/230266a))

## [15.0.2](https://github.com/informatievlaanderen/grar-common/compare/v15.0.1...v15.0.2) (2020-02-20)


### Bug Fixes

* force build ([6967256](https://github.com/informatievlaanderen/grar-common/commit/6967256))

## [15.0.1](https://github.com/informatievlaanderen/grar-common/compare/v15.0.0...v15.0.1) (2020-02-20)


### Bug Fixes

* wrap adding converters in a lock ([c0406e1](https://github.com/informatievlaanderen/grar-common/commit/c0406e1))

# [15.0.0](https://github.com/informatievlaanderen/grar-common/compare/v14.3.3...v15.0.0) (2020-02-17)


### Bug Fixes

* add PointGeometryCoordinate to have 2 decimals instead of 11 ([b512484](https://github.com/informatievlaanderen/grar-common/commit/b512484))
* correct parsing GeometryCoordinate on Culture ([81d3e7c](https://github.com/informatievlaanderen/grar-common/commit/81d3e7c))


### BREAKING CHANGES

* GeometryCoordinateValue is split into 2 classes PointGeometryCoordinateValue and
PolygonGeometryCoordinateValue

## [14.3.3](https://github.com/informatievlaanderen/grar-common/compare/v14.3.2...v14.3.3) (2020-02-11)


### Bug Fixes

* gml interior ring can be nullable ([58d0ad4](https://github.com/informatievlaanderen/grar-common/commit/58d0ad4))

## [14.3.2](https://github.com/informatievlaanderen/grar-common/compare/v14.3.1...v14.3.2) (2020-02-10)


### Bug Fixes

* json default value for nullable fields ([88b9ca1](https://github.com/informatievlaanderen/grar-common/commit/88b9ca1))

## [14.3.1](https://github.com/informatievlaanderen/grar-common/compare/v14.3.0...v14.3.1) (2020-02-03)


### Bug Fixes

* specify non nullable responses ([7529e54](https://github.com/informatievlaanderen/grar-common/commit/7529e54))

# [14.3.0](https://github.com/informatievlaanderen/grar-common/compare/v14.2.0...v14.3.0) (2020-02-01)


### Features

* upgrade netcoreapp31 and dependencies ([6901fc7](https://github.com/informatievlaanderen/grar-common/commit/6901fc7))

# [14.2.0](https://github.com/informatievlaanderen/grar-common/compare/v14.1.0...v14.2.0) (2020-01-29)


### Bug Fixes

* correct namespace ([75e8735](https://github.com/informatievlaanderen/grar-common/commit/75e8735))
* remove implicit cast from geometrycoordinatevalue ([bdc1f77](https://github.com/informatievlaanderen/grar-common/commit/bdc1f77))
* remove unused field ([617d799](https://github.com/informatievlaanderen/grar-common/commit/617d799))


### Features

* add geometrycoordinatevalue ([13cecac](https://github.com/informatievlaanderen/grar-common/commit/13cecac))
* add json serialization for points and polygons ([c958e34](https://github.com/informatievlaanderen/grar-common/commit/c958e34))

# [14.1.0](https://github.com/informatievlaanderen/grar-common/compare/v14.0.1...v14.1.0) (2019-12-25)


### Features

* add from/to bytes for shapecontent DC-144 ([df00c8e](https://github.com/informatievlaanderen/grar-common/commit/df00c8e))

## [14.0.1](https://github.com/informatievlaanderen/grar-common/compare/v14.0.0...v14.0.1) (2019-12-20)

# [14.0.0](https://github.com/informatievlaanderen/grar-common/compare/v13.2.1...v14.0.0) (2019-12-17)


### Code Refactoring

* upgrade to netcoreapp31 ([9bf3731](https://github.com/informatievlaanderen/grar-common/commit/9bf3731))


### BREAKING CHANGES

* Upgrade to .NET Core 3.1

## [13.2.1](https://github.com/informatievlaanderen/grar-common/compare/v13.2.0...v13.2.1) (2019-12-13)


### Bug Fixes

* increase timeout checking idempotency commands ([1aa58f1](https://github.com/informatievlaanderen/grar-common/commit/1aa58f1))

# [13.2.0](https://github.com/informatievlaanderen/grar-common/compare/v13.1.1...v13.2.0) (2019-11-28)


### Features

* add datetimeoffset extensions for extracts ([149c438](https://github.com/informatievlaanderen/grar-common/commit/149c438))

## [13.1.1](https://github.com/informatievlaanderen/grar-common/compare/v13.1.0...v13.1.1) (2019-11-25)


### Bug Fixes

* paket.template include upgrade previous commit ([202ec23](https://github.com/informatievlaanderen/grar-common/commit/202ec23))

# [13.1.0](https://github.com/informatievlaanderen/grar-common/compare/v13.0.5...v13.1.0) (2019-11-25)


### Features

* upgrade API package ([65a62e3](https://github.com/informatievlaanderen/grar-common/commit/65a62e3))

## [13.0.5](https://github.com/informatievlaanderen/grar-common/compare/v13.0.4...v13.0.5) (2019-11-08)


### Bug Fixes

* clarify identificator GR-1036 ([7b68d8d](https://github.com/informatievlaanderen/grar-common/commit/7b68d8d))
* clarify spatial GR-1046 ([6ecd014](https://github.com/informatievlaanderen/grar-common/commit/6ecd014))

## [13.0.4](https://github.com/informatievlaanderen/grar-common/compare/v13.0.3...v13.0.4) (2019-10-25)


### Bug Fixes

* add docs for geojson and gml point ([f8e1a79](https://github.com/informatievlaanderen/grar-common/commit/f8e1a79))

## [13.0.3](https://github.com/informatievlaanderen/grar-common/compare/v13.0.2...v13.0.3) (2019-10-24)


### Bug Fixes

* add xml for homoniemtoevoeging and fix gebouweenheidid ([6909fe1](https://github.com/informatievlaanderen/grar-common/commit/6909fe1))

## [13.0.2](https://github.com/informatievlaanderen/grar-common/compare/v13.0.1...v13.0.2) (2019-10-24)

## [13.0.1](https://github.com/informatievlaanderen/grar-common/compare/v13.0.0...v13.0.1) (2019-10-24)


### Bug Fixes

* still allow nullable versions in ctor ([240fa94](https://github.com/informatievlaanderen/grar-common/commit/240fa94))

# [13.0.0](https://github.com/informatievlaanderen/grar-common/compare/v12.1.4...v13.0.0) (2019-10-24)


### Bug Fixes

* generate xml docs for provenance ([71d0954](https://github.com/informatievlaanderen/grar-common/commit/71d0954))
* versie cannot be nullable ([e7af898](https://github.com/informatievlaanderen/grar-common/commit/e7af898))


### BREAKING CHANGES

* Versie is no longer nullable

## [12.1.4](https://github.com/informatievlaanderen/grar-common/compare/v12.1.3...v12.1.4) (2019-10-24)


### Bug Fixes

* provide xml documentation ([adbef40](https://github.com/informatievlaanderen/grar-common/commit/adbef40))

## [12.1.3](https://github.com/informatievlaanderen/grar-common/compare/v12.1.2...v12.1.3) (2019-10-21)


### Bug Fixes

* properly case language value ([d94866e](https://github.com/informatievlaanderen/grar-common/commit/d94866e))

## [12.1.2](https://github.com/informatievlaanderen/grar-common/compare/v12.1.1...v12.1.2) (2019-09-26)


### Bug Fixes

* correct namespaces in building unit legacy ([47ca945](https://github.com/informatievlaanderen/grar-common/commit/47ca945))

## [12.1.1](https://github.com/informatievlaanderen/grar-common/compare/v12.1.0...v12.1.1) (2019-09-19)


### Bug Fixes

* correct package depedency ([0c0a737](https://github.com/informatievlaanderen/grar-common/commit/0c0a737))

# [12.1.0](https://github.com/informatievlaanderen/grar-common/compare/v12.0.0...v12.1.0) (2019-09-19)


### Features

* upgrade shaperon ([c544b10](https://github.com/informatievlaanderen/grar-common/commit/c544b10))

# [12.0.0](https://github.com/informatievlaanderen/grar-common/compare/v11.1.1...v12.0.0) (2019-09-18)


### Features

* upgdated paket.template dependencies ([6118766](https://github.com/informatievlaanderen/grar-common/commit/6118766))
* upgrade nts to 2.0.0 ([6826c43](https://github.com/informatievlaanderen/grar-common/commit/6826c43))


### BREAKING CHANGES

* upgrade NTS

## [11.1.1](https://github.com/informatievlaanderen/grar-common/compare/v11.1.0...v11.1.1) (2019-09-03)


### Bug Fixes

* correctly serialise point and polygon to xml ([43a0449](https://github.com/informatievlaanderen/grar-common/commit/43a0449))

# [11.1.0](https://github.com/informatievlaanderen/grar-common/compare/v11.0.0...v11.1.0) (2019-08-22)


### Features

* bump to .net 2.2.6 ([c33b979](https://github.com/informatievlaanderen/grar-common/commit/c33b979))

# [11.0.0](https://github.com/informatievlaanderen/grar-common/compare/v10.0.1...v11.0.0) (2019-08-16)


### Features

* add setting to wait for user input or not ([2c70a4d](https://github.com/informatievlaanderen/grar-common/commit/2c70a4d))


### BREAKING CHANGES

* Add WaitForUserInput to ICommandProcessorConfig

## [10.0.1](https://github.com/informatievlaanderen/grar-common/compare/v10.0.0...v10.0.1) (2019-06-20)


### Bug Fixes

* add datamember to linear ring ([f7fff57](https://github.com/informatievlaanderen/grar-common/commit/f7fff57))

# [10.0.0](https://github.com/informatievlaanderen/grar-common/compare/v9.0.1...v10.0.0) (2019-06-20)


### Bug Fixes

* configure import feed ([1421d7e](https://github.com/informatievlaanderen/grar-common/commit/1421d7e))


### BREAKING CHANGES

* changed configuration calls

GetExecutionAssembly() returns package assembly and not the assembly of
the executing app

## [9.0.1](https://github.com/informatievlaanderen/grar-common/compare/v9.0.0...v9.0.1) (2019-06-19)


### Bug Fixes

* replace import feed id by making name lowercase ([6b4d7f2](https://github.com/informatievlaanderen/grar-common/commit/6b4d7f2))

# [9.0.0](https://github.com/informatievlaanderen/grar-common/compare/v8.2.0...v9.0.0) (2019-06-19)


### Bug Fixes

* fixing naming ([df95878](https://github.com/informatievlaanderen/grar-common/commit/df95878))


### BREAKING CHANGES

* - rename configuration calls to be inline with excisting calls
- changed type of LastStatusFor(0ImportFeed) so the ef record type is
not passed

-- Breaking change required as the last  breaking change was not picked
up by sematic versioning --

# [8.2.0](https://github.com/informatievlaanderen/grar-common/compare/v8.1.0...v8.2.0) (2019-06-18)


### Bug Fixes

* add route parameter import feed name for get status call ([1c8627f](https://github.com/informatievlaanderen/grar-common/commit/1c8627f))
* re-generate batch status migrations ([36d4608](https://github.com/informatievlaanderen/grar-common/commit/36d4608))


### Features

* add import feed to batch status ([5d698ab](https://github.com/informatievlaanderen/grar-common/commit/5d698ab))

# [8.1.0](https://github.com/informatievlaanderen/grar-common/compare/v8.0.1...v8.1.0) (2019-06-18)


### Features

* add classes for syndication polygon and point ([8cf1357](https://github.com/informatievlaanderen/grar-common/commit/8cf1357))

## [8.0.1](https://github.com/informatievlaanderen/grar-common/compare/v8.0.0...v8.0.1) (2019-06-11)


### Bug Fixes

* change reason valueobject to primitive in ProvenanceData ([f10d1ac](https://github.com/informatievlaanderen/grar-common/commit/f10d1ac))

# [8.0.0](https://github.com/informatievlaanderen/grar-common/compare/v7.2.2...v8.0.0) (2019-06-07)


### Code Refactoring

* change plan to reason and made a valueobject for it ([e47f6e0](https://github.com/informatievlaanderen/grar-common/commit/e47f6e0))


### BREAKING CHANGES

* change Plan (enum) to Reason (valueobject)

## [7.2.2](https://github.com/informatievlaanderen/grar-common/compare/v7.2.1...v7.2.2) (2019-06-03)


### Bug Fixes

* rerun semantic release due to github borked ([e9839d9](https://github.com/informatievlaanderen/grar-common/commit/e9839d9))

## [7.2.1](https://github.com/informatievlaanderen/grar-common/compare/v7.2.0...v7.2.1) (2019-06-03)


### Bug Fixes

* create HttpApiProxy base class ([862a330](https://github.com/informatievlaanderen/grar-common/commit/862a330))

# [7.2.0](https://github.com/informatievlaanderen/grar-common/compare/v7.1.0...v7.2.0) (2019-05-30)


### Features

* use default history table for crab import migrations ([34b97bd](https://github.com/informatievlaanderen/grar-common/commit/34b97bd))

# [7.1.0](https://github.com/informatievlaanderen/grar-common/compare/v7.0.0...v7.1.0) (2019-05-23)


### Features

* add crab import setup infrastructure ([52a7563](https://github.com/informatievlaanderen/grar-common/commit/52a7563))

# [7.0.0](https://github.com/informatievlaanderen/grar-common/compare/v6.2.1...v7.0.0) (2019-05-21)


### Bug Fixes

* create batch configuration interface ([bd7ba94](https://github.com/informatievlaanderen/grar-common/commit/bd7ba94))
* extract building options from CommandProcessorBuilder ([8bef304](https://github.com/informatievlaanderen/grar-common/commit/8bef304))
* remove BuildAndRun ([67216ca](https://github.com/informatievlaanderen/grar-common/commit/67216ca))
* remove Import.Xunit ([dba18f4](https://github.com/informatievlaanderen/grar-common/commit/dba18f4))
* use import batch status instead of last imported and recovery ([78cdb60](https://github.com/informatievlaanderen/grar-common/commit/78cdb60))


### Features

* add crab import status ([68873f5](https://github.com/informatievlaanderen/grar-common/commit/68873f5))
* add initialise/finalise import to apiproxy ([5c5976e](https://github.com/informatievlaanderen/grar-common/commit/5c5976e))
* add use ApiProxyFactory with builder ([baf0817](https://github.com/informatievlaanderen/grar-common/commit/baf0817))
* initialise/finalise batch based status from api ([abfddd1](https://github.com/informatievlaanderen/grar-common/commit/abfddd1))


### BREAKING CHANGES

* CHANGE
remove build and run function as fist step in splitting creating the
batch parameters from building the commandprocessor
* remove project
Import.Xunit is not used in any registry.
Removing it reduces the complextity of refactoring the Grar.Ipmort for
udates scenarios

## [6.2.1](https://github.com/informatievlaanderen/grar-common/compare/v6.2.0...v6.2.1) (2019-04-30)


### Bug Fixes

* correct nuget dependencies ([5216759](https://github.com/informatievlaanderen/grar-common/commit/5216759))

# [6.2.0](https://github.com/informatievlaanderen/grar-common/compare/v6.1.2...v6.2.0) (2019-04-30)


### Features

* update dependencies ([2d93da8](https://github.com/informatievlaanderen/grar-common/commit/2d93da8))

## [6.1.2](https://github.com/informatievlaanderen/grar-common/compare/v6.1.1...v6.1.2) (2019-04-26)

## [6.1.1](https://github.com/informatievlaanderen/grar-common/compare/v6.1.0...v6.1.1) (2019-04-23)


### Bug Fixes

* correct paket.template for Extract ([3a12bcc](https://github.com/informatievlaanderen/grar-common/commit/3a12bcc))

# [6.1.0](https://github.com/informatievlaanderen/grar-common/compare/v6.0.2...v6.1.0) (2019-04-23)


### Features

* upgraded packages ([7bf3e9e](https://github.com/informatievlaanderen/grar-common/commit/7bf3e9e))

## [6.0.2](https://github.com/informatievlaanderen/grar-common/compare/v6.0.1...v6.0.2) (2019-04-17)

## [6.0.1](https://github.com/informatievlaanderen/grar-common/compare/v6.0.0...v6.0.1) (2019-04-16)

# [6.0.0](https://github.com/informatievlaanderen/grar-common/compare/v5.3.1...v6.0.0) (2019-04-11)


### Features

* add overload provenancepipe + add position IIdempotentCHModule ([7349815](https://github.com/informatievlaanderen/grar-common/commit/7349815))


### BREAKING CHANGES

* add position to IIdempotentCommandHandlerModule

## [5.3.1](https://github.com/informatievlaanderen/grar-common/compare/v5.3.0...v5.3.1) (2019-03-04)

# [5.3.0](https://github.com/informatievlaanderen/grar-common/compare/v5.2.0...v5.3.0) (2019-03-04)


### Features

* add CaPaKey ValueObject ([e849293](https://github.com/informatievlaanderen/grar-common/commit/e849293))

# [5.2.0](https://github.com/informatievlaanderen/grar-common/compare/v5.1.1...v5.2.0) (2019-03-04)


### Features

* add transform possibility for dbfile, add shp and shx files ([9da723c](https://github.com/informatievlaanderen/grar-common/commit/9da723c))

## [5.1.1](https://github.com/informatievlaanderen/grar-common/compare/v5.1.0...v5.1.1) (2019-02-28)


### Bug Fixes

* update metadatatests to capture events ([54d823c](https://github.com/informatievlaanderen/grar-common/commit/54d823c))

# [5.1.0](https://github.com/informatievlaanderen/grar-common/compare/v5.0.1...v5.1.0) (2019-02-28)


### Features

* add interior rings for gml polygon ([4ef38cf](https://github.com/informatievlaanderen/grar-common/commit/4ef38cf))

## [5.0.1](https://github.com/informatievlaanderen/grar-common/compare/v5.0.0...v5.0.1) (2019-02-26)


### Bug Fixes

* make AddProvenance public ([224110a](https://github.com/informatievlaanderen/grar-common/commit/224110a))

# [5.0.0](https://github.com/informatievlaanderen/grar-common/compare/v4.4.0...v5.0.0) (2019-02-26)


### Code Refactoring

* remove ProvenanceCommandHandlerModule ([fd85d7e](https://github.com/informatievlaanderen/grar-common/commit/fd85d7e))


### BREAKING CHANGES

* ProvenanceCommandHandlerModule is removed, in favor of composition with pipes.

# [4.4.0](https://github.com/informatievlaanderen/grar-common/compare/v4.3.0...v4.4.0) (2019-02-26)


### Features

* add legacy building and buildingunit types ([df35fd2](https://github.com/informatievlaanderen/grar-common/commit/df35fd2))

# [4.3.0](https://github.com/informatievlaanderen/grar-common/compare/v4.2.0...v4.3.0) (2019-02-25)


### Features

* add generic extract builder functionality ([f0c63ea](https://github.com/informatievlaanderen/grar-common/commit/f0c63ea))

# [4.2.0](https://github.com/informatievlaanderen/grar-common/compare/v4.1.0...v4.2.0) (2019-02-25)


### Features

* add common extract infrastructure ([0d5f21c](https://github.com/informatievlaanderen/grar-common/commit/0d5f21c))

# [4.1.0](https://github.com/informatievlaanderen/grar-common/compare/v4.0.1...v4.1.0) (2019-02-25)


### Features

* fix the provenance pipe order ([240a041](https://github.com/informatievlaanderen/grar-common/commit/240a041))

## [4.0.1](https://github.com/informatievlaanderen/grar-common/compare/v4.0.0...v4.0.1) (2019-02-06)


### Bug Fixes

* add nuget references to dependencies ([2412d99](https://github.com/informatievlaanderen/grar-common/commit/2412d99))

# [4.0.0](https://github.com/informatievlaanderen/grar-common/compare/v3.1.3...v4.0.0) (2019-02-06)


### Code Refactoring

* move rfc3339 datetimeoffset to seperate repo ([bd90c6c](https://github.com/informatievlaanderen/grar-common/commit/bd90c6c))


### BREAKING CHANGES

* Rfc3339DateTimeOffset is now part of Be.Vlaanderen.Basisregisters.Utilities.Rfc3339DateTimeOffset

## [3.1.3](https://github.com/informatievlaanderen/grar-common/compare/v3.1.2...v3.1.3) (2019-02-06)


### Bug Fixes

* create converter for serialization issues with rfcdatetimeoffset ([20ac089](https://github.com/informatievlaanderen/grar-common/commit/20ac089))

## [3.1.2](https://github.com/informatievlaanderen/grar-common/compare/v3.1.1...v3.1.2) (2019-02-04)

## [3.1.1](https://github.com/informatievlaanderen/grar-common/compare/v3.1.0...v3.1.1) (2019-02-01)


### Bug Fixes

* use empty namespace for xml serialisation ([a21a8ca](https://github.com/informatievlaanderen/grar-common/commit/a21a8ca))

# [3.1.0](https://github.com/informatievlaanderen/grar-common/compare/v3.0.0...v3.1.0) (2019-02-01)


### Features

* identificator now serialises as an rfc3339 date ([e637bb2](https://github.com/informatievlaanderen/grar-common/commit/e637bb2))

# [3.0.0](https://github.com/informatievlaanderen/grar-common/compare/v2.0.1...v3.0.0) (2019-01-08)


### Code Refactoring

* change dependency between common and provenance ([aa43117](https://github.com/informatievlaanderen/grar-common/commit/aa43117))


### BREAKING CHANGES

* Common no longer depends on Provenance, it is the other way around.

## [2.0.1](https://github.com/informatievlaanderen/grar-common/compare/v2.0.0...v2.0.1) (2019-01-07)

# [2.0.0](https://github.com/informatievlaanderen/grar-common/compare/v1.0.0...v2.0.0) (2019-01-07)


### Features

* add agnostic version number overload to CrabProvenanceFactory ([201f574](https://github.com/informatievlaanderen/grar-common/commit/201f574))
* change version identifier to DateTimeOffset ([e734676](https://github.com/informatievlaanderen/grar-common/commit/e734676))


### BREAKING CHANGES

* change versieId for Bosa Identifier to DateTimeOffset

# 1.0.0 (2018-12-26)


### Features

* open source with EUPL-1.2 license as 'agentschap Informatie Vlaanderen' ([ea15a58](https://github.com/informatievlaanderen/grar-common/commit/ea15a58))
