# Changelog

All notable changes to this project will be documented in this file.

The format is based on [Keep a Changelog](https://keepachangelog.com/en/1.0.0/),
and this project adheres to [Semantic Versioning](https://semver.org/spec/v2.0.0.html).


<a name="0.0.0"></a>
## [0.0.0](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/releases/tag/v0.0.0) (2026-12-15)

### Features

* add builder interface ([c4ec57f](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/c4ec57f402ed14226c86fec04f458285170451bd))
* add log message for when reload fails ([f1a9596](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/f1a9596363e2bed7c6c8d3226eb302d44a5af73c))
* allow secure config provider to handle reloading config ([c2d158c](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/c2d158c872a0a7051ab34a749581308248947223))
* allow secure storage provider to raise event when storage changes and implement physical file provider in json storage provider to detect when changes occur ([4e8d3b8](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/4e8d3b88657256354fcbddd38394e0f9f6377f37))
* allow specifying json type info explicity or resolving from registered options instance ([e3e9d68](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/e3e9d68853059a2c2c83b77cd2e39034a56d846e))
* implement AEAD encryption using AES api ([923aeb4](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/923aeb4ec17ba3d2ddec722f3e0794c64cf93f7a))
* implement config builder, source, and extensions ([7c501fd](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/7c501fdf55baf5252faa2f43c8667e36c403d00e))
* implement delete async method on json storage provider ([8453381](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/8453381fe09f5598489a249cb5eb21f3e192f26b))
* implement machine key provider ([2915c32](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/2915c3227485004496d2893c8ceca11e7685b3e5))
* implement read and write methods for json file storage provider ([38daead](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/38daead9b28cf7d84311d18ebd6f617ca52900a5))
* implement readallasync method ([a8774ae](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/a8774aefe670add3c9b1684c75d99c71e80ed040))
* implement secure config and machine id key generator ([e05e959](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/e05e959378e55222484ab3c234850f2ef01aa53c))
* implement secure config provider with load method ([995d61c](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/995d61cd10088e28d73dc0d9f36f6bd3dc3ea932))
* implement static key provider ([f69317e](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/f69317efe5bb35110688cf93048de70752c61452))
* initial cli implementation ([ba927c0](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/ba927c0e18b15dec89fd655066bc2ef7de7ac773))
* make interfaces public ([344d323](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/344d3239b17cabec81b46a835cc5b71900383ed0))
* stub out secure config with dependencies ([43d64a1](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/43d64a185537fc3d902aad26fbfe4c89eba70150))
* support concurrency in json file storage provider ([c8dbde8](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/c8dbde8dc8f6cabd5071151856aa945666661c42))
* wip on aes crypto provider ([b843cf9](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/b843cf9f0858d030e9f1b5a9655ae828e5e0f8ec))
* **cli:** add keygen, list, and init commands ([e256971](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/e2569716b3077822c35aaa8723de9a9b7cee5326))

### Bug Fixes

* add null guard to WithCustomCryptoProvider in SecureConfigBuilder ([ed2a1f5](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/ed2a1f519476bf357c1ce5c5d9e2ac6360ba8e58))
* add preprocessor directives ([d6e22f9](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/d6e22f9f244dcc0eafd3527a3d93e56914a41122))
* address analyzer warnings ([dbb56a2](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/dbb56a21dd2d9191ede1f925e24051f777708fa9))
* correct nameof parameter in SecureConfigProvider null check ([12672c9](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/12672c9b21bffe133084be5243ed68ac5e7f7119))
* give json storage file default name ([6c00cef](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/6c00cef1f7dec683d53ec45ec7988fd392371dde))
* use internal json context ([f59bbb3](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/f59bbb3cacb94171934d8ba7864f98990d871437))
* use proper error level ([ca0a6dd](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/ca0a6dda870b20a5596b112ec872bd06eae490ae))
* use proper exception type ([a819a5e](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/a819a5ee2579a59dd0b020edecb100419a95d431))
* **ci:** enable AOT only for RID-specific publishes [skip ci] ([a0e398d](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/a0e398d031c32933f114e9a309a805b492632039))
* **cli:** only copy appsettings files when they exist ([b920ff8](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/b920ff8749fdf540b000e7c57a3067879ef2bbce))
* **cli:** parse command arguments without dropping the first token ([5afc07d](https://www.github.com/StevanFreeborn/stevanfreeborn.secureconfig/commit/5afc07dd47f5a1c8e8283cee63496f2dd5945dd8))

