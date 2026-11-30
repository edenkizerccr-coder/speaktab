package org.speaktab.practice;
import android.content.Context;
import android.security.keystore.*;
import java.security.KeyStore;
import javax.crypto.*;
import javax.crypto.spec.GCMParameterSpec;
import java.nio.charset.StandardCharsets;
import java.util.Base64;

/** Private app preferences contain ciphertext; encryption key stays in AndroidKeyStore. */
final class DeviceKeyStore {
 private static final String ALIAS="SpeakTabPractice-OpenAI-key-v1";
 private final Context context;
 DeviceKeyStore(Context context){this.context=context;}
 private SecretKey secret()throws Exception{KeyStore store=KeyStore.getInstance("AndroidKeyStore");store.load(null);if(store.containsAlias(ALIAS))return (SecretKey)store.getKey(ALIAS,null);KeyGenerator gen=KeyGenerator.getInstance(KeyProperties.KEY_ALGORITHM_AES,"AndroidKeyStore");gen.init(new KeyGenParameterSpec.Builder(ALIAS,KeyProperties.PURPOSE_ENCRYPT|KeyProperties.PURPOSE_DECRYPT).setBlockModes(KeyProperties.BLOCK_MODE_GCM).setEncryptionPaddings(KeyProperties.ENCRYPTION_PADDING_NONE).setKeySize(256).build());return gen.generateKey();}
 boolean hasKey(){return context.getSharedPreferences("openai-private",0).contains("ciphertext");}
 void save(String value)throws Exception{Cipher c=Cipher.getInstance("AES/GCM/NoPadding");c.init(Cipher.ENCRYPT_MODE,secret());String iv=Base64.getEncoder().encodeToString(c.getIV()),data=Base64.getEncoder().encodeToString(c.doFinal(value.getBytes(StandardCharsets.UTF_8)));if(!context.getSharedPreferences("openai-private",0).edit().putString("iv",iv).putString("ciphertext",data).commit())throw new Exception("The API key could not be saved.");}
 String read()throws Exception{var p=context.getSharedPreferences("openai-private",0);if(!hasKey())throw new Exception("Enter your API key in ChatGPT connection settings first.");Cipher c=Cipher.getInstance("AES/GCM/NoPadding");c.init(Cipher.DECRYPT_MODE,secret(),new GCMParameterSpec(128,Base64.getDecoder().decode(p.getString("iv",""))));return new String(c.doFinal(Base64.getDecoder().decode(p.getString("ciphertext",""))),StandardCharsets.UTF_8);}
 void remove()throws Exception{if(!context.getSharedPreferences("openai-private",0).edit().clear().commit())throw new Exception("Could not remove the saved API key.");KeyStore store=KeyStore.getInstance("AndroidKeyStore");store.load(null);if(store.containsAlias(ALIAS))store.deleteEntry(ALIAS);}
}
