/** Licence catalog entry. */
export interface License {
  /** SPDX or custom identifier. */
  id: string
  /** Licence title. */
  title: string
  /** Reference URL. */
  url: string | null
  /** Applies to content. */
  domainContent: boolean
  /** Applies to data. */
  domainData: boolean
  /** Applies to software. */
  domainSoftware: boolean
  /** Licence family (CC, GPL, ...). */
  family: string | null
  /** Maintaining organization. */
  maintainer: string | null
  /** Lifecycle status. */
  status: LicenseStatus
  /** Generic licence flag. */
  isGeneric: boolean
  /** Previous identifiers. */
  legacyIds: string[] | null
  /** Open Definition conformance. */
  odConformance: LicenseConformance | null
  /** Open Source Definition conformance. */
  osdConformance: LicenseConformance | null
  /** Downloaded or edited licence text, null until first fetched. */
  fullText: string | null
  /** Creation time. */
  createdAt: string
  /** Last update time. */
  updatedAt: string | null
}
