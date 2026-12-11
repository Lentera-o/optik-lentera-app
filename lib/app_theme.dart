import 'package:flutter/material.dart';
import 'package:google_fonts/google_fonts.dart';

class OptikThemePalette {
  final String id;
  final String label;
  final Color background, surface, card, primary, secondary, accent, text, muted, navBackground, navText, buttonText;
  const OptikThemePalette({
    required this.id, required this.label, required this.background,
    required this.surface, required this.card, required this.primary,
    required this.secondary, required this.accent, required this.text,
    required this.muted, required this.navBackground, required this.navText,
    required this.buttonText,
  });
}

const optikPalettes = <OptikThemePalette>[
  OptikThemePalette(id:'lentera_gold', label:'Lentera Gold', background:Color(0xFF101216), surface:Color(0xFF191C21), card:Color(0xFFFFFCF8), primary:Color(0xFFD6B56F), secondary:Color(0xFFB38B45), accent:Color(0xFF29251D), text:Color(0xFF292722), muted:Color(0xFFAAA397), navBackground:Color(0xFF111318), navText:Color(0xFFAAA397), buttonText:Colors.white),
  OptikThemePalette(id:'cream_luxury', label:'Cream Luxury', background:Color(0xFFFFF7EC), surface:Color(0xFFFFF9F1), card:Color(0xFFFFFEFC), primary:Color(0xFFB58A4C), secondary:Color(0xFF98703B), accent:Color(0xFFF1E3CF), text:Color(0xFF332B22), muted:Color(0xFF817363), navBackground:Color(0xFFFFF9F1), navText:Color(0xFF817363), buttonText:Colors.white),
  OptikThemePalette(id:'midnight', label:'Midnight', background:Color(0xFF0D1422), surface:Color(0xFF172338), card:Color(0xFF202D43), primary:Color(0xFF9BB4FF), secondary:Color(0xFF7189D2), accent:Color(0xFF263653), text:Color(0xFFEDF2FF), muted:Color(0xFFADBBD4), navBackground:Color(0xFF111B2C), navText:Color(0xFFADBBD4), buttonText:Colors.white),
  OptikThemePalette(id:'light_clean', label:'Light Clean', background:Color(0xFFF4F7FA), surface:Color(0xFFFFFFFF), card:Color(0xFFFFFFFF), primary:Color(0xFF52718B), secondary:Color(0xFF3F637F), accent:Color(0xFFE4EDF4), text:Color(0xFF263542), muted:Color(0xFF71808C), navBackground:Color(0xFFFFFFFF), navText:Color(0xFF71808C), buttonText:Colors.white),
  OptikThemePalette(id:'blush_pink', label:'Blush Pink', background:Color(0xFFFFF3F7), surface:Color(0xFFFFF8FA), card:Color(0xFFFFFFFF), primary:Color(0xFFC46F91), secondary:Color(0xFFA95176), accent:Color(0xFFF7DCE6), text:Color(0xFF4B2F3A), muted:Color(0xFF927381), navBackground:Color(0xFFFFF8FA), navText:Color(0xFF927381), buttonText:Colors.white),
];

OptikThemePalette optikPaletteFor(String id) => optikPalettes.firstWhere(
  (palette) => palette.id == id,
  orElse: () => optikPalettes.first,
);

ThemeData buildOptikTheme(OptikThemePalette p) => ThemeData(
  useMaterial3: true,
  scaffoldBackgroundColor: p.background,
  dropdownMenuTheme: DropdownMenuThemeData(
    textStyle: const TextStyle(color: Color(0xFFF5F1E8), fontSize: 14, fontWeight: FontWeight.w600),
    menuStyle: MenuStyle(
      backgroundColor: WidgetStatePropertyAll(Color(0xFF252932)),
      surfaceTintColor: const WidgetStatePropertyAll(Colors.transparent),
    ),
  ),
  popupMenuTheme: const PopupMenuThemeData(
    color: Color(0xFF252932),
    textStyle: TextStyle(color: Color(0xFFF5F1E8), fontSize: 14),
  ),
  dialogTheme: const DialogThemeData(
    backgroundColor: Color(0xFF252932),
    surfaceTintColor: Colors.transparent,
    titleTextStyle: TextStyle(color: Color(0xFFF5F1E8), fontSize: 20, fontWeight: FontWeight.w700),
    contentTextStyle: TextStyle(color: Color(0xFFE0DCD3), fontSize: 14),
  ),
  datePickerTheme: const DatePickerThemeData(
    backgroundColor: Color(0xFF252932),
    headerForegroundColor: Color(0xFFF5F1E8),
    weekdayStyle: TextStyle(color: Color(0xFFE0DCD3)),
    dayForegroundColor: WidgetStatePropertyAll(Color(0xFFF5F1E8)),
    yearForegroundColor: WidgetStatePropertyAll(Color(0xFFF5F1E8)),
  ),
  timePickerTheme: const TimePickerThemeData(
    backgroundColor: Color(0xFF252932),
    hourMinuteTextColor: Color(0xFFF5F1E8),
    dialTextColor: Color(0xFFF5F1E8),
  ),
  colorScheme: ColorScheme.fromSeed(
    seedColor: p.primary,
    brightness: Brightness.light,
    primary: p.primary,
    secondary: p.secondary,
    surface: p.surface,
    onSurface: p.text,
    onSurfaceVariant: p.muted,
  ),
  textTheme: GoogleFonts.plusJakartaSansTextTheme().apply(bodyColor: p.text, displayColor: p.text),
  iconTheme: IconThemeData(color: p.primary),
  dropdownButtonTheme: const DropdownButtonThemeData(
    textStyle: TextStyle(color: Color(0xFFF5F1E8), fontSize: 14, fontWeight: FontWeight.w600),
  ),
  dividerColor: p.primary.withValues(alpha: .22),
  textSelectionTheme: TextSelectionThemeData(
    cursorColor: p.secondary,
    selectionColor: p.primary.withValues(alpha: .22),
    selectionHandleColor: p.secondary,
  ),
  appBarTheme: AppBarTheme(
    backgroundColor: p.surface,
    foregroundColor: p.primary,
    elevation: 0,
    scrolledUnderElevation: 0,
    centerTitle: false,
  ),
  cardTheme: CardThemeData(color: p.card, elevation: 0),
  inputDecorationTheme: InputDecorationTheme(
    filled: true,
    fillColor: p.card,
    hintStyle: TextStyle(color: p.muted, fontSize: 13),
    labelStyle: TextStyle(color: p.text.withValues(alpha: .78), fontSize: 13, fontWeight: FontWeight.w600),
    floatingLabelStyle: TextStyle(color: p.secondary, fontSize: 13, fontWeight: FontWeight.w700),
    contentPadding: const EdgeInsets.symmetric(horizontal: 15, vertical: 15),
    border: OutlineInputBorder(borderRadius: BorderRadius.circular(14), borderSide: BorderSide(color: p.primary.withValues(alpha: .28))),
    enabledBorder: OutlineInputBorder(borderRadius: BorderRadius.circular(14), borderSide: BorderSide(color: p.primary.withValues(alpha: .28))),
    focusedBorder: OutlineInputBorder(borderRadius: BorderRadius.circular(14), borderSide: BorderSide(color: p.secondary, width: 1.5)),
  ),
  filledButtonTheme: FilledButtonThemeData(
    style: FilledButton.styleFrom(backgroundColor: p.secondary, foregroundColor: p.buttonText, minimumSize: const Size(48, 48), shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(14)), textStyle: const TextStyle(fontWeight: FontWeight.w700)),
  ),
  outlinedButtonTheme: OutlinedButtonThemeData(
    style: OutlinedButton.styleFrom(foregroundColor: p.secondary, minimumSize: const Size(46, 46), side: BorderSide(color: p.primary.withValues(alpha: .55)), shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(14))),
  ),
  navigationBarTheme: NavigationBarThemeData(
    backgroundColor: p.navBackground,
    indicatorColor: p.accent,
    height: 70,
    elevation: 0,
    labelBehavior: NavigationDestinationLabelBehavior.alwaysShow,
    labelTextStyle: WidgetStateProperty.resolveWith((states) => TextStyle(fontSize: 9.5, letterSpacing: .1, fontWeight: states.contains(WidgetState.selected) ? FontWeight.w800 : FontWeight.w500, color: states.contains(WidgetState.selected) ? p.primary : p.navText)),
    iconTheme: WidgetStateProperty.resolveWith((states) => IconThemeData(size: 21, color: states.contains(WidgetState.selected) ? p.primary : p.navText)),
  ),
  snackBarTheme: SnackBarThemeData(
    behavior: SnackBarBehavior.floating,
    backgroundColor: p.surface,
    contentTextStyle: TextStyle(color: p.text, fontSize: 13),
    shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(14)),
  ),
);


