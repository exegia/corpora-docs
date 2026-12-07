/** Directory user with profile fields. */
export interface User {
  /** User identity. */
  id: string
  /** Handle used in mentions and links, without the @. */
  username: string
  /** Email address. */
  email: string
  /** Full name, shown across Corpora. */
  name: string | null
  /** Portrait image URL; the UI falls back to initials. */
  avatarUrl: string | null
  /** One of VOCATIONS, or a value written before the list existed. */
  vocation: string | null
  /** One of TRADITIONS, or a value written before the list existed. */
  tradition: string | null
  /** Working languages, freeform. */
  languages: string | null
  /** Institution or society. */
  affiliation: string | null
  /** Personal or academic site, without the scheme. */
  website: string | null
  /** Short profile summary. */
  bio: string | null
  /** Account creation time. */
  createdAt: string
  /** Last profile update. */
  updatedAt: string | null
}
