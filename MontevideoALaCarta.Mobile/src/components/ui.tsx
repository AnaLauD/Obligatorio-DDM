import type { ReactNode } from 'react';
import { ActivityIndicator, Pressable, ScrollView, StyleSheet, Text, TextInput, View } from 'react-native';
import { colors } from '@/src/theme';

export function Page({ children }: { children: ReactNode }) {
  return <ScrollView style={styles.screen} contentContainerStyle={styles.page} keyboardShouldPersistTaps="handled">{children}</ScrollView>;
}

export function Heading({ title, subtitle }: { title: string; subtitle?: string }) {
  return (
    <View style={styles.heading}>
      <Text style={styles.headingTitle}>{title}</Text>
      {subtitle ? <Text style={styles.subtitle}>{subtitle}</Text> : null}
    </View>
  );
}

export function Card({ children, style }: { children: ReactNode; style?: object }) {
  return <View style={[styles.card, style]}>{children}</View>;
}

export function SectionTitle({ children }: { children: ReactNode }) {
  return <Text style={styles.sectionTitle}>{children}</Text>;
}

export function Body({ children, style }: { children: ReactNode; style?: object }) {
  return <Text style={[styles.body, style]}>{children}</Text>;
}

export function Field({
  label,
  value,
  onChangeText,
  placeholder,
  keyboardType,
  secureTextEntry,
}: {
  label: string;
  value: string;
  onChangeText: (value: string) => void;
  placeholder?: string;
  keyboardType?: 'default' | 'email-address' | 'numeric';
  secureTextEntry?: boolean;
}) {
  return (
    <View style={styles.field}>
      <Text style={styles.label}>{label}</Text>
      <TextInput
        value={value}
        onChangeText={onChangeText}
        placeholder={placeholder}
        placeholderTextColor={colors.muted}
        keyboardType={keyboardType}
        secureTextEntry={secureTextEntry}
        autoCapitalize={keyboardType === 'email-address' ? 'none' : 'sentences'}
        style={styles.input}
      />
    </View>
  );
}

export function Button({
  title,
  onPress,
  secondary = false,
  disabled = false,
  loading = false,
}: {
  title: string;
  onPress: () => void;
  secondary?: boolean;
  disabled?: boolean;
  loading?: boolean;
}) {
  return (
    <Pressable
      accessibilityRole="button"
      onPress={onPress}
      disabled={disabled || loading}
      style={({ pressed }) => [
        styles.button,
        secondary && styles.buttonSecondary,
        (disabled || loading) && styles.buttonDisabled,
        pressed && !disabled && styles.buttonPressed,
      ]}>
      {loading ? <ActivityIndicator color={secondary ? colors.forest : colors.white} /> : (
        <Text style={[styles.buttonText, secondary && styles.buttonTextSecondary]}>{title}</Text>
      )}
    </Pressable>
  );
}

export function Choice({
  label,
  selected,
  onPress,
}: {
  label: string;
  selected: boolean;
  onPress: () => void;
}) {
  return (
    <Pressable onPress={onPress} style={[styles.choice, selected && styles.choiceSelected]}>
      <Text style={[styles.choiceText, selected && styles.choiceTextSelected]}>{label}</Text>
    </Pressable>
  );
}

export function Notice({ children, danger = false }: { children: ReactNode; danger?: boolean }) {
  return <Text style={[styles.notice, danger && styles.noticeDanger]}>{children}</Text>;
}

export const commonStyles = StyleSheet.create({
  row: { flexDirection: 'row', alignItems: 'center', justifyContent: 'space-between', gap: 12 },
  gap: { gap: 10 },
  muted: { color: colors.muted },
  bold: { color: colors.ink, fontWeight: '700' },
});

const styles = StyleSheet.create({
  screen: { flex: 1, backgroundColor: colors.paper },
  page: { width: '100%', maxWidth: 720, alignSelf: 'center', padding: 20, paddingBottom: 44, gap: 16 },
  heading: { gap: 5, marginBottom: 4 },
  headingTitle: { color: colors.forest, fontSize: 28, fontWeight: '800', letterSpacing: -0.5 },
  subtitle: { color: colors.muted, fontSize: 15, lineHeight: 21 },
  card: {
    backgroundColor: colors.white,
    borderColor: colors.border,
    borderWidth: 1,
    borderRadius: 20,
    padding: 16,
    gap: 11,
    shadowColor: colors.forest,
    shadowOffset: { width: 0, height: 3 },
    shadowOpacity: 0.07,
    shadowRadius: 10,
    elevation: 2,
  },
  sectionTitle: { color: colors.forest, fontSize: 18, fontWeight: '800' },
  body: { color: colors.ink, fontSize: 15, lineHeight: 21 },
  field: { gap: 6 },
  label: { color: colors.ink, fontWeight: '700', fontSize: 13 },
  input: { borderWidth: 1, borderColor: colors.border, backgroundColor: colors.white, paddingHorizontal: 13, paddingVertical: 11, borderRadius: 12, color: colors.ink, fontSize: 15 },
  button: { minHeight: 48, backgroundColor: colors.forest, borderRadius: 15, paddingHorizontal: 18, alignItems: 'center', justifyContent: 'center' },
  buttonSecondary: { backgroundColor: colors.cream, borderWidth: 1, borderColor: colors.border },
  buttonDisabled: { opacity: 0.55 },
  buttonPressed: { opacity: 0.82 },
  buttonText: { color: colors.white, fontWeight: '800', fontSize: 15 },
  buttonTextSecondary: { color: colors.forest },
  choice: { borderWidth: 1, borderColor: colors.border, paddingVertical: 9, paddingHorizontal: 14, borderRadius: 20, backgroundColor: colors.white },
  choiceSelected: { backgroundColor: colors.forest, borderColor: colors.forest },
  choiceText: { color: colors.forest, fontWeight: '700' },
  choiceTextSelected: { color: colors.white },
  notice: { color: colors.forest, backgroundColor: '#EAF2ED', borderRadius: 12, padding: 12, lineHeight: 19 },
  noticeDanger: { color: colors.danger, backgroundColor: '#F9ECE8' },
});
